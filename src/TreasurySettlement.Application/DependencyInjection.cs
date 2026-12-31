using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TreasurySettlement.Application.Services;

namespace TreasurySettlement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<SettlementAppService>();
        services.AddScoped<SettlementAppService>();
        services.AddScoped<OutboxDispatcher>();
        return services;
    }
}
