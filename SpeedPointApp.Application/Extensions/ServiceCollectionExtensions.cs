using Microsoft.Extensions.DependencyInjection;
using SpeedPointApp.Application.Services;
using SpeedPointApp.Domain.Abstractions.Services;
namespace SpeedPointApp.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSpeedCheckPointService(this IServiceCollection services)
    {
        services
            .AddScoped<ISpeedCheckPointService, SpeedCheckPointService>();

        return services;
    }
}
