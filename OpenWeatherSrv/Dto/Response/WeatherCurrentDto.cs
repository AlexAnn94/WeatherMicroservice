namespace OpenWeatherSrv.Dto.Response;

/// <summary>
/// Contains current weather data for a resolved city.
/// </summary>
public class WeatherCurrentDto
{
    /// <summary>Resolved city name as returned by the geocoding API.</summary>
    public string City { get; set; } = string.Empty;

    /// <summary>Country name where the city is located.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Latitude of the resolved city location.</summary>
    public double Latitude { get; set; }

    /// <summary>Longitude of the resolved city location.</summary>
    public double Longitude { get; set; }

    /// <summary>Current temperature value.</summary>
    public double Temperature { get; set; }

    /// <summary>Unit of the temperature value. Always "°C".</summary>
    public string TemperatureUnit { get; set; } = "°C";

    /// <summary>Current wind speed value.</summary>
    public double Windspeed { get; set; }

    /// <summary>Unit of the wind speed value. Always "km/h".</summary>
    public string WindspeedUnit { get; set; } = "km/h";

    /// <summary>Wind direction in degrees (0–360).</summary>
    public double Winddirection { get; set; }

    /// <summary>Indicates whether it is daytime (true) or nighttime (false).</summary>
    public bool IsDay { get; set; }

    /// <summary>WMO weather interpretation code returned by Open-Meteo.</summary>
    public int WeatherCode { get; set; }

    /// <summary>Human-readable description mapped from <see cref="WeatherCode"/>.</summary>
    public string WeatherDescription { get; set; } = string.Empty;

    /// <summary>Timestamp of the current weather observation.</summary>
    public DateTime Time { get; set; }
}
