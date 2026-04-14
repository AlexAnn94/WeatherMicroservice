using Microsoft.AspNetCore.Mvc;
using OpenWeatherSrv.Dto.Common;
using OpenWeatherSrv.Dto.Request;
using OpenWeatherSrv.Dto.Response;
using OpenWeatherSrv.RestController.Ft_OpenWeather.Rest.Handlers;

namespace OpenWeatherSrv.RestController.Ft_OpenWeather.Rest.Facade;

/// <summary>
/// Exposes weather endpoints via REST.
/// Thin controller — delegates all logic to <see cref="IWeatherRestHandler"/>.
/// </summary>
[ApiController]
[Route("api/weather")]
public class WeatherController(IWeatherRestHandler weatherHandler) : ControllerBase
{
    /// <summary>
    /// Returns the current weather for the specified city.
    /// </summary>
    /// <param name="request">Query parameters containing the city name.</param>
    /// <returns>
    /// 200 OK with <see cref="WeatherCurrentDto"/> on success.
    /// 400 BadRequest with <see cref="OutcomeDto"/> if the city name is empty.
    /// 404 NotFound with <see cref="OutcomeDto"/> if the city is not found.
    /// </returns>
    [HttpGet("current")]
    public Task<IActionResult> RstfGetCurrentWeather([FromQuery] WeatherCurrentRequestDto request)
        => weatherHandler.RsthGetCurrentWeatherAsync(request);

    /// <summary>
    /// Returns a multi-day weather forecast for the specified city.
    /// </summary>
    /// <param name="request">Query parameters containing the city name and number of days (1–16).</param>
    /// <returns>
    /// 200 OK with <see cref="WeatherForecastDto"/> on success.
    /// 400 BadRequest with <see cref="OutcomeDto"/> if the city name is empty.
    /// 404 NotFound with <see cref="OutcomeDto"/> if the city is not found.
    /// </returns>
    [HttpGet("forecast")]
    public Task<IActionResult> RstfGetWeatherForecast([FromQuery] WeatherForecastRequestDto request)
        => weatherHandler.RsthGetWeatherForecastAsync(request);
}
