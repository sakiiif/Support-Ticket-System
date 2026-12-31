using Microsoft.Extensions.DependencyInjection;

namespace SupportTicketSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Application services get registered here as features are added.
        return services;
    }
}
