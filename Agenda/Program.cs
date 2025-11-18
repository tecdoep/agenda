using Agenda.Context;
using Agenda.Instance;
using Agenda.Interfaces.BD;
using Agenda.Interfaces.Repository;
using Agenda.Interfaces.Service;
using Agenda.Models;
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
/*builder.Services.AddScoped<ISqlExecutor>(provider =>
        new SqlExecutor(connectionString: configuration.GetConnectionString("DBAgenda") ?? ""));
*/
builder.Services.AddScoped<IAgendaSqlExecutor>(provider =>
    new AgendaSqlExecutor(configuration.GetConnectionString("DBAgenda") ?? ""));

builder.Services.AddScoped<IOtraBaseSqlExecutor>(provider =>
    new OtraBaseSqlExecutor(configuration.GetConnectionString("DBGestion") ?? ""));
// Add services to the container.
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IDataMapper, DataMapper>();
builder.Services.AddScoped<IDatabaseService, DatabaseService>();
builder.Services.AddScoped< DatabaseServiceGestion>();
//controllers
builder.Services.AddControllers();
//Repositorios
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IRepository<Estado>, EstadoRepository>();
builder.Services.AddScoped<IRepository<Municipio>, MunicipioRepository>();
builder.Services.AddScoped<IRepository<Localidad>, LocalidadRepository>();
builder.Services.AddScoped<IEventoRepository, EventoRepository>();
builder.Services.AddScoped<IRepository<Funcionario>, FuncionariosRepository>();
builder.Services.AddScoped<IRepository<TipoVestimenta>, TipoVestimentaRepository>();
builder.Services.AddScoped<IDbRepositoryManager, RepositoryManager>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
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
builder.Services.AddEndpointsApiExplorer();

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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        options.ConfigObject.Filter = "true";
    });
    app.UseExceptionHandler("/error-development");
}
else
{
    app.UseExceptionHandler("/error");
}

app.UseHttpsRedirection();
app.UseCors("AllowAllOrigins");
app.UseOutputCache();
app.UseAuthorization();
app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Map("/error-development", handler =>
{
    handler.Run(async context =>
    {
        var exceptionHandler = context.Features.Get<IExceptionHandlerFeature>();
        await context.Response.WriteAsJsonAsync(new
        {
            success = 0,
            error = exceptionHandler?.Error.Message,
            stackTrace = exceptionHandler?.Error.StackTrace
        });
    });
});

app.Map("/error", handler =>
{
    handler.Run(async context =>
    {
        await context.Response.WriteAsJsonAsync(new
        {
            success = 0,
            error = "Internal Server Error"
        });
    });
});
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error no manejado");

        if (app.Environment.IsDevelopment())
        {
            throw; // Para ver el stacktrace en desarrollo
        }
        else
        {
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new { error = "Internal Server Error" });
        }
    }
});

app.Run();
