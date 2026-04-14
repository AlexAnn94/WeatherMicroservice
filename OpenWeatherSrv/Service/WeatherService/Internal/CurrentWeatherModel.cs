using System.Text.Json.Serialization;

namespace OpenWeatherSrv.Service.WeatherService.Internal;

/// <summary>
/// Represents the "current_weather" block in the Open-Meteo Forecast API response.
/// </summary>
internal class CurrentWeatherModel
{
    /// <summary>Current temperature in °C.</summary>
    [JsonPropertyName("temperature")]
    public double Temperature { get; set; }

    /// <summary>Current wind speed in km/h.</summary>
    [JsonPropertyName("windspeed")]
    public double Windspeed { get; set; }

    /// <summary>WMO weather interpretation code.</summary>
    [JsonPropertyName("weathercode")]
    public int WeatherCode { get; set; }

    /// <summary>Wind direction in degrees (0–360).</summary>
    [JsonPropertyName("winddirection")]
    public double Winddirection { get; set; }

    /// <summary>Indicates whether it is daytime (1) or nighttime (0).</summary>
    [JsonPropertyName("is_day")]
    public int IsDay { get; set; }

    /// <summary>ISO 8601 timestamp of the observation (e.g. "2026-04-14T10:00").</summary>
    [JsonPropertyName("time")]
    public string Time { get; set; } = string.Empty;
}
