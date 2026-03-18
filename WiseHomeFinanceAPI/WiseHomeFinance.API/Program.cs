using Microsoft.EntityFrameworkCore;
using Autofac.Extensions.DependencyInjection;
using Autofac;
using System.Text.Json.Serialization;
using WiseHomeFinance.Infrastructure.IOC;
using WiseHomeFinance.Application.Mappers;
using WiseHomeFinance.Infrastructure.Data.Context;
using WiseHomeFinance.API.Middleware;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// CORS — em desenvolvimento aceita qualquer origem; em produção restringe às origens configuradas
var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .WithExposedHeaders("X-Pagination");
        }
        else
        {
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials()
                  .WithExposedHeaders("X-Pagination");
        }
    });
});

// Controllers — ignora ciclos de referência e campos nulos na serialização JSON
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// Documentação da API (Swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Gastos Residenciais API",
        Version = "v1",
        Description = "API do sistema de controle de gastos residenciais"
    });
});

// Banco de dados — SQL Server com retry automático em caso de falha transitória
builder.Services.AddDbContext<WiseHomeFinanceContext>(options =>
    options.UseSqlServer(
        configuration.GetConnectionString("Default"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null)));

// Injeção de dependência com Autofac — registros em ConfigurationIOC
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterModule(new ModuleIOC());
});

// AutoMapper — escaneia os perfis do assembly da Application
builder.Services.AddAutoMapper(typeof(AutoMapperProfiles).Assembly);

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
if (builder.Environment.IsDevelopment())
    builder.Logging.AddDebug();

var app = builder.Build();

// Tratamento global de exceções (deve ser o primeiro middleware do pipeline)
app.UseGlobalExceptionHandler();

// CORS
app.UseCors("CorsPolicy");

// Swagger — disponível apenas em desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Gastos Residenciais API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
