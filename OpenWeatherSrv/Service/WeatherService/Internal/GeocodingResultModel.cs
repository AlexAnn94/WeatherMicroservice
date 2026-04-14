using System.Text.Json.Serialization;

namespace OpenWeatherSrv.Service.WeatherService.Internal;

/// <summary>
/// Represents a single location entry returned by the Open-Meteo Geocoding API.
/// </summary>
internal class GeocodingResultModel
{
    /// <summary>Internal Open-Meteo location identifier.</summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }

    /// <summary>Resolved city name.</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Latitude of the location in decimal degrees.</summary>
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    /// <summary>Longitude of the location in decimal degrees.</summary>
    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    /// <summary>Full country name (e.g. "Italy").</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;

    /// <summary>ISO 3166-1 alpha-2 country code (e.g. "IT").</summary>
    [JsonPropertyName("country_code")]
    public string CountryCode { get; set; } = string.Empty;
}
