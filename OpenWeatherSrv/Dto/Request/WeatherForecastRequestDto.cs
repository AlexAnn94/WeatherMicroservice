namespace OpenWeatherSrv.Dto.Request;

/// <summary>
/// Request DTO for retrieving a multi-day weather forecast by city name.
/// </summary>
public class WeatherForecastRequestDto
{
    /// <summary>
    /// Name of the city to retrieve the forecast for (e.g. "Rome", "Milan").
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Number of forecast days to return. Accepted range: 1–16.
    /// Values outside this range are clamped automatically. Defaults to 7.
    /// </summary>
    public int Days { get; set; } = 7;
}
