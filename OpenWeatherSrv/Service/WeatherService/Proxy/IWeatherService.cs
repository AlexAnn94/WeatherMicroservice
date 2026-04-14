using OpenWeatherSrv.Dto.Request;
using OpenWeatherSrv.Dto.Response;

namespace OpenWeatherSrv.Service.WeatherService.Proxy;

/// <summary>
/// Defines the contract exposed by the weather service proxy to the RestController layer.
/// Acts as the entry point of the service layer, aggregating the underlying handler calls.
/// </summary>
public interface IWeatherService
{
    /// <summary>
    /// Returns current weather data for the city specified in <paramref name="request"/>.
    /// </summary>
    /// <param name="request">Request containing the city name.</param>
    /// <returns>Current weather mapped to <see cref="WeatherCurrentDto"/>.</returns>
    Task<WeatherCurrentDto> SvcfReadCurrentWeatherAsync(WeatherCurrentRequestDto request);

    /// <summary>
    /// Returns a multi-day weather forecast for the city specified in <paramref name="request"/>.
    /// </summary>
    /// <param name="request">Request containing the city name and number of days (1–16).</param>
    /// <returns>Forecast mapped to <see cref="WeatherForecastDto"/>.</returns>
    Task<WeatherForecastDto> SvcfReadWeatherForecastAsync(WeatherForecastRequestDto request);
}
