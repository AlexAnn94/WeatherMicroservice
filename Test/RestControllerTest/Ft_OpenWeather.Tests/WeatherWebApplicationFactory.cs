using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Ft_OpenWeather.Tests;

/// <summary>
/// Custom WebApplicationFactory that boots the full OpenWeatherSrv pipeline for integration tests.
/// Overrides configuration to load appsettings.test.json when present.
/// </summary>
internal class WeatherWebApplicationFactory : WebApplicationFactory<Program>
{
    /// <summary>
    /// Injects the test-specific configuration file before the host starts.
    /// </summary>
    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            configBuilder.AddJsonFile("appsettings.test.json", optional: true, reloadOnChange: false);
        });

        return base.CreateHost(builder);
    }
}
