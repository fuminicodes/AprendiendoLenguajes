using Microsoft.Extensions.DependencyInjection;
using MediatR;
using System.Reflection;

namespace AprendiendoLenguajes.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // MediatR
        services.AddMediatR(cfg => 
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        return services;
    }
}