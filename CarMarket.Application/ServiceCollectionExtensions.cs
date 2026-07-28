using CarMarket.Application.Cars;
using Microsoft.Extensions.DependencyInjection;

namespace CarMarket.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICarService, CarService>();
        return services;
    }
}
