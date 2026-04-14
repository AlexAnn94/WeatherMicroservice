using Microsoft.AspNetCore.Mvc;
using OpenWeatherSrv.Dto.Common;
using OpenWeatherSrv.Dto.Request;
using OpenWeatherSrv.Service.WeatherService.Proxy;

namespace OpenWeatherSrv.RestController.Ft_OpenWeather.Rest.Handlers;

/// <summary>
/// REST handler for weather operations.
/// Receives requests from the controller, delegates to <see cref="IWeatherService"/>,
/// and maps exceptions to the correct HTTP status codes using <see cref="OutcomeDto"/>.
/// </summary>
public class WeatherRestHandler(IWeatherService weatherService) : IWeatherRestHandler
{
    private readonly IWeatherService _weatherService = weatherService
        ?? throw new ArgumentNullException(nameof(weatherService));

    /// <inheritdoc/>
    public async Task<IActionResult> RsthGetCurrentWeatherAsync(WeatherCurrentRequestDto request)
    {
        try
        {
            // Delegate to service proxy — returns data directly on success
            var result = await _weatherService.SvcfReadCurrentWeatherAsync(request);
            return new OkObjectResult(result);
        }
        catch (ArgumentException ex)
        {
            // Invalid input (e.g. empty city name) → 400
            return new BadRequestObjectResult(new OutcomeDto(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            // City not found or no data returned → 404
            return new NotFoundObjectResult(new OutcomeDto(ex.Message));
        }
    }

    /// <inheritdoc/>
    public async Task<IActionResult> RsthGetWeatherForecastAsync(WeatherForecastRequestDto request)
    {
        try
        {
            // Delegate to service proxy — returns data directly on success
            var result = await _weatherService.SvcfReadWeatherForecastAsync(request);
            return new OkObjectResult(result);
        }
        catch (ArgumentException ex)
        {
            // Invalid input (e.g. empty city name) → 400
            return new BadRequestObjectResult(new OutcomeDto(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            // City not found or no data returned → 404
            return new NotFoundObjectResult(new OutcomeDto(ex.Message));
        }
    }
}
