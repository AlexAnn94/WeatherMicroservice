using Microsoft.AspNetCore.Mvc;
using OpenWeatherSrv.Dto.Request;

namespace OpenWeatherSrv.RestController.Ft_OpenWeather.Rest.Handlers;

/// <summary>
/// Defines the contract for the weather REST handler.
/// Bridges the controller layer and the service layer,
/// handling exceptions and mapping them to appropriate HTTP responses.
/// </summary>
public interface IWeatherRestHandler
{
    /// <summary>
    /// Handles the current weather request and returns an <see cref="IActionResult"/>.
    /// Returns 200 OK with <see cref="Dto.Response.WeatherCurrentDto"/> on success.
    /// Returns 400 BadRequest or 404 NotFound with <see cref="Dto.Common.OutcomeDto"/> on error.
    /// </summary>
    /// <param name="request">Request containing the city name.</param>
    Task<IActionResult> RsthGetCurrentWeatherAsync(WeatherCurrentRequestDto request);

    /// <summary>
    /// Handles the weather forecast request and returns an <see cref="IActionResult"/>.
    /// Returns 200 OK with <see cref="Dto.Response.WeatherForecastDto"/> on success.
    /// Returns 400 BadRequest or 404 NotFound with <see cref="Dto.Common.OutcomeDto"/> on error.
    /// </summary>
    /// <param name="request">Request containing the city name and number of days.</param>
    Task<IActionResult> RsthGetWeatherForecastAsync(WeatherForecastRequestDto request);
}
