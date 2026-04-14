namespace OpenWeatherSrv.Service.WeatherService.Mapper;

/// <summary>
/// Maps Open-Meteo WMO weather interpretation codes to human-readable descriptions.
/// Reference: https://open-meteo.com/en/docs
/// </summary>
internal static class WeatherCodeDescriptions
{
    private static readonly Dictionary<int, string> Descriptions = new()
    {
        { 0,  "Clear sky" },
        { 1,  "Mainly clear" },
        { 2,  "Partly cloudy" },
        { 3,  "Overcast" },
        { 45, "Fog" },
        { 48, "Depositing rime fog" },
        { 51, "Light drizzle" },
        { 53, "Moderate drizzle" },
        { 55, "Dense drizzle" },
        { 61, "Slight rain" },
        { 63, "Moderate rain" },
        { 65, "Heavy rain" },
        { 71, "Slight snow fall" },
        { 73, "Moderate snow fall" },
        { 75, "Heavy snow fall" },
        { 77, "Snow grains" },
        { 80, "Slight rain showers" },
        { 81, "Moderate rain showers" },
        { 82, "Violent rain showers" },
        { 85, "Slight snow showers" },
        { 86, "Heavy snow showers" },
        { 95, "Thunderstorm" },
        { 96, "Thunderstorm with slight hail" },
        { 99, "Thunderstorm with heavy hail" }
    };

    public static string GetDescription(int code) =>
        Descriptions.TryGetValue(code, out var description)
            ? description
            : "Unknown weather condition";
}
