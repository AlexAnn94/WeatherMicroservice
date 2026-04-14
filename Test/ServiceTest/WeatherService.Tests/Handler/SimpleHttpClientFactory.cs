namespace WeatherService.Tests.Handler;

/// <summary>
/// Minimal <see cref="IHttpClientFactory"/> implementation for integration tests.
/// Creates a plain <see cref="HttpClient"/> with no base address or default headers,
/// suitable for testing real HTTP calls to external APIs (Open-Meteo).
/// </summary>
internal class SimpleHttpClientFactory : IHttpClientFactory
{
    /// <summary>
    /// Returns a new <see cref="HttpClient"/> instance.
    /// The <paramref name="name"/> parameter is ignored — all clients are equivalent.
    /// </summary>
    public HttpClient CreateClient(string name) => new();
}
