using OpenWeatherSrv.Dto.Request;
using OpenWeatherSrv.Dto.Response;
using OpenWeatherSrv.Service.WeatherService.Handler;

namespace OpenWeatherSrv.Service.WeatherService.Proxy;

/// <summary>
/// Proxy implementation of <see cref="IWeatherService"/>.
/// Delegates all calls to the underlying <see cref="IWeatherServiceHandler"/>.
/// This layer is the boundary between the RestController and the service logic.
/// </summary>
public class WeatherService(IWeatherServiceHandler weatherServiceHandler) : IWeatherService
{
    private readonly IWeatherServiceHandler _weatherServiceHandler = weatherServiceHandler
        ?? throw new ArgumentNullException(nameof(weatherServiceHandler));

    /// <inheritdoc/>
    public Task<WeatherCurrentDto> SvcfReadCurrentWeatherAsync(WeatherCurrentRequestDto request)
        => _weatherServiceHandler.SvchReadCurrentWeatherAsync(request);

    /// <inheritdoc/>
    public Task<WeatherForecastDto> SvcfReadWeatherForecastAsync(WeatherForecastRequestDto request)
        => _weatherServiceHandler.SvchReadWeatherForecastAsync(request);
}
