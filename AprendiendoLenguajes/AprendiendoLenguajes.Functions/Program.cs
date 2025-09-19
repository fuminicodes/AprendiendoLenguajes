using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AprendiendoLenguajes.Application;
using AprendiendoLenguajes.Infrastructure;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

// Configuración específica para Azure Functions
var configuration = builder.Configuration;

// Servicios de telemetría
builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

// Capas de la aplicación
builder.Services
    .AddApplication()
    .AddInfrastructure(configuration);

builder.Build().Run();
