using OpenWeatherSrv.Dto.Request;
using OpenWeatherSrv.Dto.Response;

namespace OpenWeatherSrv.Service.WeatherService.Handler;

/// <summary>
/// Defines the contract for the weather service handler.
/// Responsible for resolving city coordinates and fetching weather data from Open-Meteo.
/// </summary>
public interface IWeatherServiceHandler
{
    /// <summary>
    /// Fetches current weather for the city specified in <paramref name="request"/>.
    /// </summary>
    /// <param name="request">Request containing the city name.</param>
    /// <returns>Current weather data mapped to <see cref="WeatherCurrentDto"/>.</returns>
    /// <exception cref="ArgumentException">Thrown when the city name is empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the city is not found or the API returns no data.</exception>
    Task<WeatherCurrentDto> SvchReadCurrentWeatherAsync(WeatherCurrentRequestDto request);

    /// <summary>
    /// Fetches a multi-day weather forecast for the city specified in <paramref name="request"/>.
    /// The number of days is clamped to the range 1–16.
    /// </summary>
    /// <param name="request">Request containing the city name and number of days.</param>
    /// <returns>Forecast data mapped to <see cref="WeatherForecastDto"/>.</returns>
    /// <exception cref="ArgumentException">Thrown when the city name is empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the city is not found or the API returns no data.</exception>
    Task<WeatherForecastDto> SvchReadWeatherForecastAsync(WeatherForecastRequestDto request);
}
