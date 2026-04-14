using System.Text.Json;

namespace Ft_OpenWeather.Tests.Handlers;

/// <summary>
/// Base class for all weather HTTP integration tests.
/// Boots the full ASP.NET Core pipeline via <see cref="WeatherWebApplicationFactory"/>
/// and provides a shared <see cref="HttpClient"/> and common test constants.
/// </summary>
internal abstract class WeatherTestBase
{
    /// <summary>Factory that boots the real OpenWeatherSrv application.</summary>
    protected WeatherWebApplicationFactory _factory = null!;

    /// <summary>HTTP client that sends requests to the in-memory test server.</summary>
    protected HttpClient _client = null!;

    /// <summary>Base route for all weather endpoints.</summary>
    protected const string API_BASE = "/api/weather";

    /// <summary>Valid city used as default test input.</summary>
    protected const string TEST_CITY = "Rome";

    /// <summary>Number of forecast days used in forecast tests.</summary>
    protected const int TEST_FORECAST_DAYS = 3;

    /// <summary>
    /// JSON deserializer options shared across all tests.
    /// Case-insensitive to tolerate camelCase / PascalCase differences.
    /// </summary>
    protected static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>Creates the factory and HTTP client before each test.</summary>
    [SetUp]
    public void Initialize()
    {
        _factory = new WeatherWebApplicationFactory();
        _client  = _factory.CreateClient();
    }

    /// <summary>Disposes the HTTP client and factory after each test.</summary>
    [TearDown]
    public void Cleanup()
    {
        _client.Dispose();
        _factory.Dispose();
    }
}
