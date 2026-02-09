using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using StackOverMetrics.Application.Abstractions;
using StackOverMetrics.Domain.Repositories;
using StackOverMetrics.Infrastructure.Http;
using StackOverMetrics.Infrastructure.Persistence.Data;
using StackOverMetrics.Infrastructure.Persistence.Repositories;
using StackOverMetrics.Infrastructure.RefitClients;
using StackOverMetrics.Infrastructure.StackOverflow;

namespace StackOverMetrics.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
                                                    IConfiguration config) =>
         services.AddRepositoryManager()
                 .AddDatabase(config)
                 .AddStackOverflowRefitClient(config)
                 .AddStackOverflowService();

    private static IServiceCollection AddRepositoryManager(this IServiceCollection services) =>
       services.AddScoped<IRepositoryManager, RepositoryManager>();

    private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Database connection string 'database' is not configured.");

        services.AddDbContext<StackOverMetricsDbContext>(options =>
        {
            options.UseNpgsql(connectionString);

        });
        return services;
    }


    private static IServiceCollection AddStackOverflowRefitClient(this IServiceCollection services, IConfiguration configuration)
    {
        var stackExchangeSection = configuration.GetSection("StackOverflow");

        services.Configure<StackOverflowOptions>(stackExchangeSection);

        //if (string.IsNullOrWhiteSpace(apiKey))
        //    throw new InvalidOperationException("'API Key' is not configured.");

        services.AddTransient<StackOverflowApiKeyHandler>();
        services.AddTransient<RefitLoggingHandler>();


        services.AddRefitClient<IStackOverflowApi>()
                .ConfigureHttpClient(c =>
                {
                    c.BaseAddress = new Uri("https://api.stackexchange.com/2.3");
                    c.DefaultRequestHeaders.UserAgent.ParseAdd("StackOverMetrics/1.0 (contact: solomon@example.com)");
                })
                .AddHttpMessageHandler<StackOverflowApiKeyHandler>()
                .AddHttpMessageHandler<RefitLoggingHandler>();

        return services;
    }
    private static IServiceCollection AddStackOverflowService(this IServiceCollection services) =>
        services.AddScoped<IStackOverflowService, StackOverflowService>();
}
