using System.Net;
using System.Net.Http.Json;
using OpenWeatherSrv.Dto.Common;
using OpenWeatherSrv.Dto.Response;

namespace Ft_OpenWeather.Tests.Handlers;

/// <summary>
/// Integration tests for the weather HTTP endpoints.
/// Tests run against the full ASP.NET Core pipeline (real HTTP stack, real Open-Meteo calls).
/// Pattern: send HTTP request → assert status code → assert response body.
/// </summary>
[TestFixture]
internal class WeatherReadTests : WeatherTestBase
{
    #region Current Weather

    /// <summary>
    /// A valid city name must return 200 OK with populated weather data.
    /// </summary>
    [Test]
    public async Task Should_Get_CurrentWeather_Successfully()
    {
        var response = await _client.GetAsync($"{API_BASE}/current?city={TEST_CITY}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var result = await response.Content.ReadFromJsonAsync<WeatherCurrentDto>(JsonOptions);
        Assert.That(result,                    Is.Not.Null);
        Assert.That(result!.City,              Is.Not.Empty);
        Assert.That(result.Country,            Is.Not.Empty);
        Assert.That(result.WeatherDescription, Is.Not.Empty);
    }

    /// <summary>
    /// An unknown city must return 404 NotFound with an error message.
    /// </summary>
    [Test]
    public async Task Should_Return_NotFound_For_Unknown_City()
    {
        var response = await _client.GetAsync($"{API_BASE}/current?city=CityThatDoesNotExistXYZ999");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

        var result = await response.Content.ReadFromJsonAsync<OutcomeDto>(JsonOptions);
        Assert.That(result,               Is.Not.Null);
        Assert.That(result!.ErrorMessage, Is.Not.Empty);
    }

    /// <summary>
    /// An empty city name must return 400 BadRequest with an error message.
    /// </summary>
    [Test]
    public async Task Should_Return_BadRequest_For_Empty_City()
    {
        var response = await _client.GetAsync($"{API_BASE}/current?city=");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

        var result = await response.Content.ReadFromJsonAsync<OutcomeDto>(JsonOptions);
        Assert.That(result!.ErrorMessage, Is.Not.Empty);
    }

    #endregion

    #region Forecast

    /// <summary>
    /// A valid city with an explicit day count must return exactly that many daily entries.
    /// </summary>
    [Test]
    public async Task Should_Get_Forecast_With_Requested_Days()
    {
        var response = await _client.GetAsync($"{API_BASE}/forecast?city={TEST_CITY}&days={TEST_FORECAST_DAYS}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var result = await response.Content.ReadFromJsonAsync<WeatherForecastDto>(JsonOptions);
        Assert.That(result,                Is.Not.Null);
        Assert.That(result!.City,          Is.Not.Empty);
        Assert.That(result.DailyForecasts, Has.Count.EqualTo(TEST_FORECAST_DAYS));
    }

    /// <summary>
    /// When days is omitted the default value of 7 must be used.
    /// </summary>
    [Test]
    public async Task Should_Get_Forecast_With_Default_7_Days()
    {
        var response = await _client.GetAsync($"{API_BASE}/forecast?city={TEST_CITY}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var result = await response.Content.ReadFromJsonAsync<WeatherForecastDto>(JsonOptions);
        Assert.That(result!.DailyForecasts, Has.Count.EqualTo(7));
    }

    /// <summary>
    /// A days value above 16 must be clamped — the response must never exceed 16 entries.
    /// </summary>
    [Test]
    public async Task Should_Clamp_Forecast_Days_To_Maximum_16()
    {
        var response = await _client.GetAsync($"{API_BASE}/forecast?city={TEST_CITY}&days=100");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var result = await response.Content.ReadFromJsonAsync<WeatherForecastDto>(JsonOptions);
        Assert.That(result!.DailyForecasts.Count, Is.LessThanOrEqualTo(16));
    }

    /// <summary>
    /// An unknown city in a forecast request must return 404 NotFound with an error message.
    /// </summary>
    [Test]
    public async Task Should_Return_NotFound_For_Unknown_City_In_Forecast()
    {
        var response = await _client.GetAsync($"{API_BASE}/forecast?city=CityThatDoesNotExistXYZ999&days=3");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

        var result = await response.Content.ReadFromJsonAsync<OutcomeDto>(JsonOptions);
        Assert.That(result!.ErrorMessage, Is.Not.Empty);
    }

    #endregion
}
