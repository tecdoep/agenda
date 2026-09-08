using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Agenda.Db.Context;
using Agenda.Db.Interfaces.DB;
using Agenda.Db.Repositories;
using Agenda.Infrastructure.BackgroundServices;
using Agenda.Infrastructure.Context.Reports;
using Agenda.Infrastructure.Services;
using Agenda.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File("Logs/log.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();

var configuration = builder.Configuration;
builder.Host.UseSerilog();

var connStringDBAgenda = configuration.GetConnectionString("DBAgenda");
var connStringDBGestion = configuration.GetConnectionString("DBGestion");
var jwtKey = configuration["JWT:Key"];

if (string.IsNullOrEmpty(connStringDBAgenda))
    throw new InvalidOperationException("ConnectionStrings:DBAgenda is not configured. Set it via appsettings.Local.json, user secrets, or environment variable 'ConnectionStrings__DBAgenda'.");
if (string.IsNullOrEmpty(connStringDBGestion))
    throw new InvalidOperationException("ConnectionStrings:DBGestion is not configured.");
if (string.IsNullOrEmpty(jwtKey) || jwtKey.Length < 32)
    throw new InvalidOperationException("JWT:Key is not configured or is too short (minimum 32 characters).");

builder.Services.AddScoped<IAgendaSqlExecutor>(_ =>
    new AgendaSqlExecutor(connStringDBAgenda!));

builder.Services.AddScoped<IOtraBaseSqlExecutor>(_ =>
    new OtraBaseSqlExecutor(connStringDBGestion!));

builder.Services.AddSingleton<IJwtService, JwtService>();
builder.Services.AddSingleton<IRefreshTokenStore, RefreshTokenStore>();
builder.Services.AddSingleton<RefreshTokenStore>();
builder.Services.AddHostedService<RefreshTokenCleanupService>();
builder.Services.AddSingleton<IDataMapper, DataMapper>();
builder.Services.AddScoped<IDatabaseService, DatabaseService>();
builder.Services.AddScoped<IDatabaseGestionService, DatabaseServiceGestion>();

// Servicios de email en segundo plano
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddSingleton<BackgroundEmailService>();
builder.Services.AddSingleton<IBackgroundEmailService>(sp => sp.GetRequiredService<BackgroundEmailService>());
builder.Services.AddHostedService<EmailSenderHostedService>();

// Servicio de notificaciones de eventos
builder.Services.AddScoped<IEventoNotificationService, EventoNotificationService>();
builder.Services.AddMemoryCache();
builder.Services.AddControllers();

builder.Services.AddScoped<IRepository<TipoApoyo>, TipoApoyoRepository>();
builder.Services.AddScoped<IRepository<TipoPersona>, TipoPersonaRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IEstadoRepository, EstadoRepository>();
builder.Services.AddScoped<IRepository<Municipio>, MunicipioRepository>();
builder.Services.AddScoped<IRepository<Localidad>, LocalidadRepository>();
builder.Services.AddScoped<IEventoRepository, EventoRepository>();
builder.Services.AddScoped<ISeguimientoRepository, SeguimientoRepository>();
builder.Services.AddScoped<IFuncionariosRepository, FuncionariosRepository>();
builder.Services.AddScoped<IFuncionariosGestionRepository, FuncionariosGestionRepository>();
builder.Services.AddScoped<IRepository<TipoVestimenta>, TipoVestimentaRepository>();
builder.Services.AddScoped<IUsuarioFuncionarioRepository, UsuarioFuncionarioRepository>();
builder.Services.AddScoped<IEventoGestionRepository, EventoGestionRepository>();
builder.Services.AddScoped<IRepository<Estatus>, EstatusRepository>();
builder.Services.AddScoped<IEventosSharedRepository, EventosSharedRepository>();
builder.Services.AddScoped<IRolRepository, RolRepository>();
builder.Services.AddScoped<IPermisoRepository, PermisoRepository>();
builder.Services.AddSingleton<WordReportGenerator>();
builder.Services.AddSingleton<ExcelReportGenerator>();
builder.Services.AddSingleton<PdfReportGenerator>();
builder.Services.AddSingleton<IReportGeneratorFactory, ReportGeneratorFactory>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IDbRepositoryManager, RepositoryManager>();

builder.Services.AddScoped<IEventoRelationshipLoader, EventoRelationshipLoader>();
builder.Services.AddScoped<IEventoGestionManager, EventoGestionManager>();

builder.Services.AddScoped<EventoService>();
builder.Services.AddScoped<IEventoService>(sp =>
    new EventoServiceNotificationDecorator(
        sp.GetRequiredService<EventoService>(),
        sp.GetRequiredService<IEventoNotificationService>(),
        sp.GetRequiredService<IDbRepositoryManager>(),
        sp.GetRequiredService<ILogger<EventoServiceNotificationDecorator>>()));
builder.Services.AddScoped<ISeguimientoService, SeguimientoService>();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddFixedWindowLimiter("Login", config =>
    {
        config.PermitLimit = 5;
        config.Window = TimeSpan.FromMinutes(1);
        config.QueueLimit = 0;
    });

    options.AddFixedWindowLimiter("Strict", config =>
    {
        config.PermitLimit = 10;
        config.Window = TimeSpan.FromMinutes(1);
        config.QueueLimit = 0;
    });
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = configuration["JWT:Issuer"],
        ValidAudience = configuration["JWT:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey!))
    };
});

builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "Agenda API", Version = "v1" });

    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Intorduce un token válido",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddOutputCache(options =>
{
    options.DefaultExpirationTimeSpan = TimeSpan.FromSeconds(60);
    options.AddPolicy("UserPolicy", policy =>
       policy.VaryByValue(context =>
       {
           var userId = context.User.FindFirst("id")?.Value ?? "anon";
           return new KeyValuePair<string, string>("userId", userId);
       }));
});

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins", policy =>
    {
        if (allowedOrigins.Length == 0 || allowedOrigins.Any(o => o == "*"))
        {
            policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
            return;
        }        
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});



builder.Services.AddScoped<IPermisoCacheService, PermisoCacheService>();
builder.Services.AddScoped<IAuthorizationHandler, PermisoAuthorizationHandler>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermisoPolicyProvider>();
var app = builder.Build();

//app.UseStaticFiles();

app.UseExceptionHandler(appError =>
{
    appError.Run(async context =>
    {
        var exceptionHandlerFeature = context.Features.Get<IExceptionHandlerFeature>();
        if (exceptionHandlerFeature?.Error != null)
        {
            var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError(exceptionHandlerFeature.Error, "Error no manejado en la aplicaci�n");

            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";

                if (app.Environment.IsDevelopment())
                {
                    await context.Response.WriteAsJsonAsync(new
                    {
                        success = 0,
                        error = exceptionHandlerFeature.Error.Message,
                        stackTrace = exceptionHandlerFeature.Error.StackTrace
                    });
                }
                else
                {
                    await context.Response.WriteAsJsonAsync(new { success = 0, error = "Internal Server Error" });
                }
            }
        }
    });
});


//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    //options.SwaggerEndpoint("/agenda_prod/swagger/v1/swagger.json", "v1");
    //options.SwaggerEndpoint("/agenda_backend/swagger/v1/swagger.json", "v1");
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.ConfigObject.Filter = "true";
});
//}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowAllOrigins");
app.UseRateLimiter();
app.UseOutputCache(); 
app.UseAuthorization();
app.MapControllers();
app.Run();
