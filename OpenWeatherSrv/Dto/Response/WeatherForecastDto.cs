namespace OpenWeatherSrv.Dto.Response;

/// <summary>
/// Contains a multi-day weather forecast for a resolved city.
/// </summary>
public class WeatherForecastDto
{
    /// <summary>Resolved city name as returned by the geocoding API.</summary>
    public string City { get; set; } = string.Empty;

    /// <summary>Country name where the city is located.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>List of daily forecast entries ordered by date ascending.</summary>
    public List<WeatherForecastDayDto> DailyForecasts { get; set; } = [];
}
