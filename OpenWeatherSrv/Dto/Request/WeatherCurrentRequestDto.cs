namespace OpenWeatherSrv.Dto.Request;

/// <summary>
/// Request DTO for retrieving current weather data by city name.
/// </summary>
public class WeatherCurrentRequestDto
{
    /// <summary>
    /// Name of the city to retrieve weather for (e.g. "Rome", "Milan").
    /// </summary>
    public string City { get; set; } = string.Empty;
}
