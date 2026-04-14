using System.Text.Json.Serialization;

namespace OpenWeatherSrv.Service.WeatherService.Internal;

/// <summary>
/// Root response model from the Open-Meteo Forecast API.
/// Mirrors the top-level JSON structure of the forecast endpoint response.
/// </summary>
internal class ForecastResponseModel
{
    /// <summary>
    /// Current weather block. Populated only when "current_weather=true"
    /// is included in the request URL.
    /// </summary>
    [JsonPropertyName("current_weather")]
    public CurrentWeatherModel? CurrentWeather { get; set; }

    /// <summary>
    /// Daily forecast block. Populated only when "daily=..." variables
    /// are included in the request URL.
    /// </summary>
    [JsonPropertyName("daily")]
    public DailyForecastModel? Daily { get; set; }
}
