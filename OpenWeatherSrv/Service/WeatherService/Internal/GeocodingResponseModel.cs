using System.Text.Json.Serialization;

namespace OpenWeatherSrv.Service.WeatherService.Internal;

/// <summary>
/// Root response model from the Open-Meteo Geocoding API.
/// Mirrors the JSON structure: { "results": [...] }
/// </summary>
internal class GeocodingResponseModel
{
    /// <summary>List of matching locations. Null or empty when the city is not found.</summary>
    [JsonPropertyName("results")]
    public List<GeocodingResultModel>? Results { get; set; }
}
