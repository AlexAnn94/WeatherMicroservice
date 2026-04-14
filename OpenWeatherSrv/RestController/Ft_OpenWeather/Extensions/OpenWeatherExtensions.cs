using OpenWeatherSrv.RestController.Ft_OpenWeather.Rest.Handlers;
using OpenWeatherSrv.Service.WeatherService.Handler;
using OpenWeatherSrv.Service.WeatherService.Proxy;

namespace OpenWeatherSrv.RestController.Ft_OpenWeather.Extensions;

/// <summary>
/// Extension methods for registering all OpenWeather feature dependencies into the DI container.
/// Call <see cref="AddOpenWeatherServices"/> once from <c>Program.cs</c>.
/// </summary>
public static class OpenWeatherExtensions
{
    /// <summary>
    /// Registers the service handler, service proxy and REST handler as scoped dependencies.
    /// Also registers the <see cref="IHttpClientFactory"/> used by <see cref="WeatherServiceHandler"/>.
    /// </summary>
    /// <param name="services">The application's service collection.</param>
    /// <returns>The same <paramref name="services"/> instance for fluent chaining.</returns>
    public static IServiceCollection AddOpenWeatherServices(this IServiceCollection services)
    {
        // HttpClient factory — used by WeatherServiceHandler to call Open-Meteo
        services.AddHttpClient();

        // Service layer
        services.AddScoped<IWeatherServiceHandler, WeatherServiceHandler>();
        services.AddScoped<IWeatherService, WeatherService>();

        // RestController layer
        services.AddScoped<IWeatherRestHandler, WeatherRestHandler>();

        return services;
    }
}
