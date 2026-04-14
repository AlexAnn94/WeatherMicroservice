namespace OpenWeatherSrv.Dto.Response;

/// <summary>
/// Weather data for a single day within a forecast.
/// </summary>
public class WeatherForecastDayDto
{
    /// <summary>Calendar date this forecast entry refers to.</summary>
    public DateOnly Date { get; set; }

    /// <summary>Maximum temperature of the day in °C.</summary>
    public double MaxTemperature { get; set; }

    /// <summary>Minimum temperature of the day in °C.</summary>
    public double MinTemperature { get; set; }

    /// <summary>Total precipitation sum for the day in mm.</summary>
    public double PrecipitationSum { get; set; }

    /// <summary>WMO weather interpretation code returned by Open-Meteo.</summary>
    public int WeatherCode { get; set; }

    /// <summary>Human-readable description mapped from <see cref="WeatherCode"/>.</summary>
    public string WeatherDescription { get; set; } = string.Empty;
}
