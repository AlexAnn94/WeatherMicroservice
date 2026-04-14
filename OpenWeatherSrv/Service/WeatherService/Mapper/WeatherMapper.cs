using OpenWeatherSrv.Dto.Response;
using OpenWeatherSrv.Service.WeatherService.Handler;
using OpenWeatherSrv.Service.WeatherService.Internal;

namespace OpenWeatherSrv.Service.WeatherService.Mapper;

/// <summary>
/// Converts Open-Meteo internal response models into application-level DTOs.
/// All methods are static — no state is required for mapping.
/// </summary>
internal static class WeatherMapper
{
    /// <summary>
    /// Maps a geocoding result and a current weather model to a <see cref="WeatherCurrentDto"/>.
    /// </summary>
    /// <param name="location">Geocoded city information (name, country, coordinates).</param>
    /// <param name="current">Current weather data from Open-Meteo.</param>
    /// <returns>A populated <see cref="WeatherCurrentDto"/>.</returns>
    internal static WeatherCurrentDto ToWeatherCurrentDto(
        GeocodingResultModel location,
        CurrentWeatherModel current)
        => new()
        {
            City               = location.Name,
            Country            = location.Country,
            Latitude           = location.Latitude,
            Longitude          = location.Longitude,
            Temperature        = current.Temperature,
            Windspeed          = current.Windspeed,
            Winddirection      = current.Winddirection,
            IsDay              = current.IsDay == 1,
            WeatherCode        = current.WeatherCode,
            WeatherDescription = WeatherCodeDescriptions.GetDescription(current.WeatherCode),
            Time               = DateTime.Parse(current.Time)
        };

    /// <summary>
    /// Maps a geocoding result and a daily forecast model to a <see cref="WeatherForecastDto"/>.
    /// Each entry in <paramref name="daily"/> parallel arrays becomes one <see cref="WeatherForecastDayDto"/>.
    /// </summary>
    /// <param name="location">Geocoded city information.</param>
    /// <param name="daily">Daily forecast arrays from Open-Meteo.</param>
    /// <returns>A populated <see cref="WeatherForecastDto"/>.</returns>
    internal static WeatherForecastDto ToWeatherForecastDto(
        GeocodingResultModel location,
        DailyForecastModel daily)
        => new()
        {
            City           = location.Name,
            Country        = location.Country,
            DailyForecasts = daily.Time
                .Select((date, i) => ToWeatherForecastDayDto(
                    date,
                    daily.TemperatureMax.ElementAtOrDefault(i),
                    daily.TemperatureMin.ElementAtOrDefault(i),
                    daily.PrecipitationSum.ElementAtOrDefault(i),
                    daily.WeatherCode.ElementAtOrDefault(i)))
                .ToList()
        };

    /// <summary>
    /// Maps a single day's parallel-array values to a <see cref="WeatherForecastDayDto"/>.
    /// Null values from Open-Meteo are replaced with 0 as a safe default.
    /// </summary>
    /// <param name="date">ISO 8601 date string (e.g. "2026-04-14").</param>
    /// <param name="maxTemp">Maximum temperature in °C.</param>
    /// <param name="minTemp">Minimum temperature in °C.</param>
    /// <param name="precip">Total precipitation in mm.</param>
    /// <param name="code">WMO weather interpretation code.</param>
    private static WeatherForecastDayDto ToWeatherForecastDayDto(
        string date,
        double? maxTemp,
        double? minTemp,
        double? precip,
        int? code)
    {
        var weatherCode = code ?? 0;
        return new WeatherForecastDayDto
        {
            Date               = DateOnly.Parse(date),
            MaxTemperature     = maxTemp ?? 0,
            MinTemperature     = minTemp ?? 0,
            PrecipitationSum   = precip  ?? 0,
            WeatherCode        = weatherCode,
            WeatherDescription = WeatherCodeDescriptions.GetDescription(weatherCode)
        };
    }
}
