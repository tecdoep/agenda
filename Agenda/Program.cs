using Agenda.Context;
using Agenda.Context.Reports;
using Agenda.Instance;
using Agenda.Interfaces.BD;
using Agenda.Interfaces.Reports;
using Agenda.Interfaces.Repository;
using Agenda.Interfaces.Service;
using Agenda.Models;
using Agenda.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File("Logs/log.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();

var configuration = builder.Configuration;
builder.Host.UseSerilog();

builder.Services.AddScoped<IAgendaSqlExecutor>(provider =>
    new AgendaSqlExecutor(configuration.GetConnectionString("DBAgenda") ?? ""));

builder.Services.AddScoped<IOtraBaseSqlExecutor>(provider =>
    new OtraBaseSqlExecutor(configuration.GetConnectionString("DBGestion") ?? ""));

builder.Services.AddSingleton<IJwtService, JwtService>();
builder.Services.AddSingleton<IDataMapper, DataMapper>();
builder.Services.AddScoped<IDatabaseService, DatabaseService>();
builder.Services.AddScoped<IDatabaseGestionService, DatabaseServiceGestion>();

builder.Services.AddControllers();

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IRepository<Estado>, EstadoRepository>();
builder.Services.AddScoped<IRepository<Municipio>, MunicipioRepository>();
builder.Services.AddScoped<IRepository<Localidad>, LocalidadRepository>();
builder.Services.AddScoped<IEventoRepository, EventoRepository>();
builder.Services.AddScoped<IFuncionariosRepository, FuncionariosRepository>();
builder.Services.AddScoped<IRepository<TipoVestimenta>, TipoVestimentaRepository>();
builder.Services.AddSingleton<WordReportGenerator>();
builder.Services.AddSingleton<ExcelReportGenerator>();
builder.Services.AddSingleton<PdfReportGenerator>();
builder.Services.AddSingleton<IReportGeneratorFactory, ReportGeneratorFactory>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IDbRepositoryManager, RepositoryManager>();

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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]!))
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
            new string[]{}
        }
    });
});

builder.Services.AddOutputCache(options =>
{
    options.DefaultExpirationTimeSpan = TimeSpan.FromSeconds(60);
});

var allowAllOrigins = builder.Configuration.GetValue<string>("AllowedHosts")!.Split(",");

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder => builder.WithOrigins(allowAllOrigins)
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});

var app = builder.Build();

app.UseExceptionHandler(appError =>
{
    appError.Run(async context =>
    {
        var exceptionHandlerFeature = context.Features.Get<IExceptionHandlerFeature>();
        if (exceptionHandlerFeature?.Error != null)
        {
            var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError(exceptionHandlerFeature.Error, "Error no manejado en la aplicación");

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
    //options.SwaggerEndpoint("/agenda_backend/swagger/v1/swagger.json", "v1");
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.ConfigObject.Filter = "true";
});
//}

app.UseHttpsRedirection();
app.UseCors("AllowAllOrigins");
app.UseOutputCache();
app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Run();
