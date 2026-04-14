using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using OpenWeatherSrv.Dto.Request;
using OpenWeatherSrv.Dto.Response;
using OpenWeatherSrv.Service.WeatherService.Internal;
using OpenWeatherSrv.Service.WeatherService.Mapper;

namespace OpenWeatherSrv.Service.WeatherService.Handler;

/// <summary>
/// Handles weather data retrieval from the Open-Meteo API.
/// Performs two HTTP calls per request:
///   1. Geocoding API  — resolves city name to latitude/longitude.
///   2. Forecast API   — fetches weather data for those coordinates.
/// Results are converted to application DTOs via <see cref="WeatherMapper"/>.
/// </summary>
public class WeatherServiceHandler : IWeatherServiceHandler
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<WeatherServiceHandler> _logger;

    private const string GeocodingBaseUrl = "https://geocoding-api.open-meteo.com/v1/search";
    private const string ForecastBaseUrl  = "https://api.open-meteo.com/v1/forecast";

    /// <summary>
    /// Initializes a new instance of <see cref="WeatherServiceHandler"/>.
    /// </summary>
    /// <param name="httpClientFactory">Factory used to create <see cref="HttpClient"/> instances.</param>
    /// <param name="logger">Logger for error and diagnostic messages.</param>
    public WeatherServiceHandler(
        IHttpClientFactory httpClientFactory,
        ILogger<WeatherServiceHandler> logger)
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        _logger            = logger            ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<WeatherCurrentDto> SvchReadCurrentWeatherAsync(WeatherCurrentRequestDto request)
    {
        try
        {
            var location = await ResolveLocationAsync(request.City);

            var client   = _httpClientFactory.CreateClient();
            var url      = BuildCurrentWeatherUrl(location.Latitude, location.Longitude);
            var forecast = await client.GetFromJsonAsync<ForecastResponseModel>(url);

            if (forecast?.CurrentWeather == null)
                throw new InvalidOperationException($"No current weather data returned for '{request.City}'.");

            return WeatherMapper.ToWeatherCurrentDto(location, forecast.CurrentWeather);
        }
        catch (Exception ex) when (ex is not ArgumentException && ex is not InvalidOperationException)
        {
            _logger.LogError(ex, "Unexpected error retrieving current weather for city: {City}", request.City);
            throw new InvalidOperationException(
                $"Unexpected error retrieving current weather for '{request.City}'.", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<WeatherForecastDto> SvchReadWeatherForecastAsync(WeatherForecastRequestDto request)
    {
        try
        {
            // Clamp days to the Open-Meteo free tier limit of 1–16
            var days     = Math.Clamp(request.Days, 1, 16);
            var location = await ResolveLocationAsync(request.City);

            var client   = _httpClientFactory.CreateClient();
            var url      = BuildForecastUrl(location.Latitude, location.Longitude, days);
            var forecast = await client.GetFromJsonAsync<ForecastResponseModel>(url);

            if (forecast?.Daily == null)
                throw new InvalidOperationException($"No forecast data returned for '{request.City}'.");

            return WeatherMapper.ToWeatherForecastDto(location, forecast.Daily);
        }
        catch (Exception ex) when (ex is not ArgumentException && ex is not InvalidOperationException)
        {
            _logger.LogError(ex, "Unexpected error retrieving forecast for city: {City}", request.City);
            throw new InvalidOperationException(
                $"Unexpected error retrieving forecast for '{request.City}'.", ex);
        }
    }

    // -------------------------------------------------------------------------
    // Private helpers
    // -------------------------------------------------------------------------

    /// <summary>
    /// Calls the Open-Meteo Geocoding API to resolve a city name into coordinates.
    /// </summary>
    /// <param name="city">City name to resolve.</param>
    /// <returns>The first matching <see cref="GeocodingResultModel"/>.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="city"/> is null or whitespace.</exception>
    /// <exception cref="InvalidOperationException">Thrown when no matching city is found.</exception>
    private async Task<GeocodingResultModel> ResolveLocationAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City name cannot be empty.", nameof(city));

        var client = _httpClientFactory.CreateClient();
        var url    = $"{GeocodingBaseUrl}?name={Uri.EscapeDataString(city)}&count=1&language=en&format=json";
        var result = await client.GetFromJsonAsync<GeocodingResponseModel>(url);

        if (result?.Results == null || result.Results.Count == 0)
            throw new InvalidOperationException($"City '{city}' not found.");

        return result.Results[0];
    }

    /// <summary>
    /// Builds the Open-Meteo Forecast URL for current weather.
    /// Uses InvariantCulture to ensure decimal separator is always a dot.
    /// </summary>
    private static string BuildCurrentWeatherUrl(double latitude, double longitude)
    {
        var lat = latitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var lon = longitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return $"{ForecastBaseUrl}?latitude={lat}&longitude={lon}&current_weather=true&timezone=auto";
    }

    /// <summary>
    /// Builds the Open-Meteo Forecast URL for the daily forecast.
    /// Requests max/min temperature, precipitation and weather code for each day.
    /// </summary>
    private static string BuildForecastUrl(double latitude, double longitude, int days)
    {
        var lat = latitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var lon = longitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return $"{ForecastBaseUrl}?latitude={lat}&longitude={lon}" +
               $"&daily=temperature_2m_max,temperature_2m_min,precipitation_sum,weathercode" +
               $"&timezone=auto&forecast_days={days}";
    }
}
