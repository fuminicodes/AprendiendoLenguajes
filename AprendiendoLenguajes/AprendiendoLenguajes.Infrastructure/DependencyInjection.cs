using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using AprendiendoLenguajes.Domain.Abstractions;
using AprendiendoLenguajes.Infrastructure.Data;
using AprendiendoLenguajes.Infrastructure.Repositories;
using AprendiendoLenguajes.Infrastructure.Configuration;

namespace AprendiendoLenguajes.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Configuración con Options Pattern
        services.Configure<DatabaseOptions>(
            configuration.GetSection(DatabaseOptions.SectionName));

        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
        {
            var dbOptions = serviceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value;
            var connectionString = dbOptions.ConnectionString 
                ?? configuration["ConnectionStrings__DefaultConnection"] 
                ?? configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: dbOptions.MaxRetryCount,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorCodesToAdd: null);
                npgsqlOptions.CommandTimeout(dbOptions.CommandTimeout);
            });

            if (dbOptions.EnableDetailedErrors)
                options.EnableDetailedErrors();
            
            if (dbOptions.EnableSensitiveDataLogging)
                options.EnableSensitiveDataLogging();
        });

        // Health Checks
        //services.AddHealthChecks()
        //    .AddNpgSql(configuration.GetConnectionString("DefaultConnection")!, 
        //        name: "postgresql");

        // Unit of Work (para operaciones de escritura)
        services.AddScoped<IUnitOfWork>(provider => 
            provider.GetRequiredService<ApplicationDbContext>());

        // Repositorios de escritura (CQRS Command side)
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();

        // Connection Factory para Dapper
        services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();

        // Repositorios de lectura con Dapper (CQRS Query side)
        services.AddScoped<IUserReadRepository, UserReadRepository>();
        services.AddScoped<ICourseReadRepository, CourseReadRepository>();
        services.AddScoped<IUserProgressReadRepository, UserProgressReadRepository>();

        return services;
    }
}