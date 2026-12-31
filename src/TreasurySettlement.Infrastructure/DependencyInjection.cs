using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TreasurySettlement.Application.Abstractions;
using TreasurySettlement.Infrastructure.Messaging;
using TreasurySettlement.Infrastructure.Persistence;
using TreasurySettlement.Infrastructure.Time;

namespace TreasurySettlement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("TreasurySettlement");
        services.AddDbContext<TreasurySettlementDbContext>(options =>
        {
            if (string.IsNullOrWhiteSpace(connectionString) || connectionString.Contains("InMemory", StringComparison.OrdinalIgnoreCase))
            {
                options.UseInMemoryDatabase("treasury-settlement");
            }
            else
            {
                options.UseNpgsql(connectionString);
            }
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<TreasurySettlementDbContext>());
        services.AddScoped<IBatchRepository, BatchRepository>();
        services.AddScoped<IOutboxStore, OutboxStore>();
        services.AddSingleton<IClock, SystemClock>();

        var bootstrap = configuration["Kafka:BootstrapServers"];
        var topic = configuration["Kafka:Topic"] ?? "treasury.settlement";
        if (string.IsNullOrWhiteSpace(bootstrap))
        {
            services.AddSingleton<IEventPublisher, LoggingEventPublisher>();
        }
        else
        {
            services.AddSingleton<IEventPublisher>(sp =>
                new KafkaEventPublisher(bootstrap, topic, sp.GetRequiredService<ILogger<KafkaEventPublisher>>()));
        }

        return services;
    }
}
