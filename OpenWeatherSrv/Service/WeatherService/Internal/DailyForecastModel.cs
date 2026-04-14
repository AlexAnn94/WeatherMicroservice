using System.Text.Json.Serialization;

namespace OpenWeatherSrv.Service.WeatherService.Internal;

/// <summary>
/// Represents the "daily" block in the Open-Meteo Forecast API response.
/// Each property is a parallel array indexed by day position.
/// </summary>
internal class DailyForecastModel
{
    /// <summary>List of ISO 8601 date strings (e.g. "2026-04-14"), one per day.</summary>
    [JsonPropertyName("time")]
    public List<string> Time { get; set; } = [];

    /// <summary>Daily maximum temperatures in °C. Null when data is unavailable.</summary>
    [JsonPropertyName("temperature_2m_max")]
    public List<double?> TemperatureMax { get; set; } = [];

    /// <summary>Daily minimum temperatures in °C. Null when data is unavailable.</summary>
    [JsonPropertyName("temperature_2m_min")]
    public List<double?> TemperatureMin { get; set; } = [];

    /// <summary>Daily total precipitation in mm. Null when data is unavailable.</summary>
    [JsonPropertyName("precipitation_sum")]
    public List<double?> PrecipitationSum { get; set; } = [];

    /// <summary>WMO weather interpretation codes, one per day. Null when data is unavailable.</summary>
    [JsonPropertyName("weathercode")]
    public List<int?> WeatherCode { get; set; } = [];
}
