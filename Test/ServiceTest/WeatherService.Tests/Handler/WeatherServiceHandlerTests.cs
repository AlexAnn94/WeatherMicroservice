using Microsoft.Extensions.Logging.Abstractions;
using OpenWeatherSrv.Dto.Request;
using OpenWeatherSrv.Service.WeatherService.Handler;

namespace WeatherService.Tests.Handler;

/// <summary>
/// Integration tests for <see cref="WeatherServiceHandler"/>.
/// Tests call the real Open-Meteo API — no mocks.
/// Purpose: verify that geocoding, HTTP calls and mapping all work end-to-end
/// at the service layer, independently from the HTTP controller stack.
/// </summary>
[TestFixture]
public class WeatherServiceHandlerTests
{
    private IWeatherServiceHandler _handler = null!;

    /// <summary>
    /// Initializes the handler with a real HttpClientFactory and a NullLogger
    /// (log output suppressed — we only care about return values and exceptions).
    /// </summary>
    [SetUp]
    public void Initialize()
    {
        _handler = new WeatherServiceHandler(
            new SimpleHttpClientFactory(),
            NullLogger<WeatherServiceHandler>.Instance);
    }

    #region Current Weather

    /// <summary>
    /// A valid city name must return a populated <see cref="OpenWeatherSrv.Dto.Response.WeatherCurrentDto"/>.
    /// </summary>
    [Test]
    public async Task Should_Fetch_CurrentWeather_For_Valid_City()
    {
        var request = new WeatherCurrentRequestDto { City = "Milan" };

        var result = await _handler.SvchReadCurrentWeatherAsync(request);

        Assert.That(result,                    Is.Not.Null);
        Assert.That(result.City,               Is.Not.Empty);
        Assert.That(result.Country,            Is.Not.Empty);
        Assert.That(result.WeatherDescription, Is.Not.Empty);
    }

    /// <summary>
    /// A city that does not exist must throw <see cref="InvalidOperationException"/>.
    /// </summary>
    [Test]
    public void Should_Throw_InvalidOperationException_For_Unknown_City()
    {
        var request = new WeatherCurrentRequestDto { City = "CityThatDoesNotExistXYZ999" };

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _handler.SvchReadCurrentWeatherAsync(request));
    }

    /// <summary>
    /// An empty city name must throw <see cref="ArgumentException"/> before any HTTP call is made.
    /// </summary>
    [Test]
    public void Should_Throw_ArgumentException_For_Empty_City()
    {
        var request = new WeatherCurrentRequestDto { City = string.Empty };

        Assert.ThrowsAsync<ArgumentException>(
            () => _handler.SvchReadCurrentWeatherAsync(request));
    }

    #endregion

    #region Forecast

    /// <summary>
    /// A valid city with a specific day count must return exactly that many daily entries.
    /// </summary>
    [Test]
    public async Task Should_Fetch_Forecast_For_Valid_City()
    {
        var request = new WeatherForecastRequestDto { City = "Milan", Days = 3 };

        var result = await _handler.SvchReadWeatherForecastAsync(request);

        Assert.That(result,                Is.Not.Null);
        Assert.That(result.DailyForecasts, Has.Count.EqualTo(3));
        Assert.That(result.DailyForecasts[0].WeatherDescription, Is.Not.Empty);
    }

    /// <summary>
    /// A days value above 16 must be clamped — the response must never exceed 16 entries.
    /// </summary>
    [Test]
    public async Task Should_Clamp_Forecast_Days_When_Exceeding_Maximum()
    {
        var request = new WeatherForecastRequestDto { City = "Milan", Days = 100 };

        var result = await _handler.SvchReadWeatherForecastAsync(request);

        Assert.That(result.DailyForecasts.Count, Is.LessThanOrEqualTo(16));
    }

    /// <summary>
    /// A city that does not exist must throw <see cref="InvalidOperationException"/>.
    /// </summary>
    [Test]
    public void Should_Throw_InvalidOperationException_For_Unknown_City_In_Forecast()
    {
        var request = new WeatherForecastRequestDto { City = "CityThatDoesNotExistXYZ999", Days = 3 };

        Assert.ThrowsAsync<InvalidOperationException>(
            () => _handler.SvchReadWeatherForecastAsync(request));
    }

    #endregion
}
