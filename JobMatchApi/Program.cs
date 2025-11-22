using System.Diagnostics;
using JobMatchApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Controllers
builder.Services.AddControllers();

// *** CONFIGURAÇÃO DO DB CONTEXT ***
// Em Development -> InMemory (não precisa de Oracle)
// Em outros ambientes -> Oracle (para atender o requisito da disciplina)
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("OracleConnection");
    options.UseOracle(connectionString);
});

// Health Checks
builder.Services.AddHealthChecks();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (opcional)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Middleware simples de logging/tracing
app.Use(async (context, next) =>
{
    var logger = context.RequestServices.GetRequiredService<ILoggerFactory>()
        .CreateLogger("RequestLogging");

    var stopwatch = Stopwatch.StartNew();
    logger.LogInformation("Request {method} {path} started", context.Request.Method, context.Request.Path);

    await next();

    stopwatch.Stop();
    logger.LogInformation("Request {method} {path} finished with {statusCode} in {elapsed} ms",
        context.Request.Method,
        context.Request.Path,
        context.Response.StatusCode,
        stopwatch.ElapsedMilliseconds);
});

// Swagger SEM depender do ambiente (se quiser pode voltar o if depois)
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");

// Se o HTTPS estiver atrapalhando, pode comentar a linha abaixo
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Health check
app.MapHealthChecks("/health");

app.Run();

// Necessário para WebApplicationFactory nos testes
public partial class Program { }
