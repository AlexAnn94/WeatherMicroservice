using OpenWeatherSrv.RestController.Ft_OpenWeather.Extensions;

// -----------------------------------------------------------------
// WebApplication builder
// Creates the host with default configuration (appsettings.json,
// environment variables, command-line args, logging).
// -----------------------------------------------------------------
var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------
// Service registration (Dependency Injection container)
// -----------------------------------------------------------------

// Registers all MVC controllers found in this assembly.
// Required to serve the WeatherController endpoints.
builder.Services.AddControllers();

// Registers the full OpenWeather feature stack:
//   - IHttpClientFactory          → used by WeatherServiceHandler to call Open-Meteo
//   - IWeatherServiceHandler      → geocoding + forecast HTTP calls + mapping
//   - IWeatherService             → service proxy exposed to the REST layer
//   - IWeatherRestHandler         → exception handling + HTTP status code mapping
// All dependencies are registered as Scoped (one instance per HTTP request).
builder.Services.AddOpenWeatherServices();

// Registers the API explorer needed by Swashbuckle to discover endpoints
// and generate the OpenAPI specification at runtime.
builder.Services.AddEndpointsApiExplorer();

// Configures Swagger / OpenAPI document generation.
// The generated JSON spec is served at /swagger/v1/swagger.json.
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title       = "OpenWeather Microservice",
        Version     = "v1",
        Description = "Exposes weather data from Open-Meteo (free, no API key required). " +
                      "Endpoints: GET /api/weather/current and GET /api/weather/forecast."
    });
});

// -----------------------------------------------------------------
// HTTP pipeline (middleware) — order matters
// -----------------------------------------------------------------

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Serves the raw OpenAPI JSON spec at /swagger/v1/swagger.json.
    app.UseSwagger();

    // Serves the interactive Swagger UI at http://localhost:{port}/swagger.
    // RoutePrefix = "swagger" is the standard convention.
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "OpenWeather Microservice v1");
        options.RoutePrefix = "swagger";
    });
}
else
{
    // In non-development environments (staging, production) redirect
    // all HTTP traffic to HTTPS for security.
    // Disabled in Development to avoid port-resolution warnings when
    // running without an HTTPS certificate configured.
    app.UseHttpsRedirection();
}

// Enables the ASP.NET Core authorization middleware.
// No policies are defined in this microservice, but the middleware
// is kept in the pipeline as a placeholder for future auth requirements.
app.UseAuthorization();

// Maps controller routes discovered via reflection (WeatherController).
app.MapControllers();

app.Run();

// Exposes the Program class as public partial so that WebApplicationFactory<Program>
// in the test projects can reference and boot this application in memory.
public partial class Program { }
