# OpenWeather Microservice

A REST microservice built with **ASP.NET Core 8** that exposes real-time weather data from the free public **Open-Meteo** API.  
No API key required. No database. No paid dependencies.

---

## Table of Contents

1. [What it does](#what-it-does)
2. [Solution structure](#solution-structure)
3. [Layered architecture](#layered-architecture)
   - [Dto](#dto)
   - [RestController](#restcontroller)
   - [Service](#service)
4. [Exposed endpoints](#exposed-endpoints)
5. [Open-Meteo data source](#open-meteo-data-source)
6. [Tests](#tests)
7. [How to improve the microservice](#how-to-improve-the-microservice)
8. [How to build a UI](#how-to-build-a-ui)

---

## What it does

The microservice accepts a city name, resolves it to geographic coordinates via the Open-Meteo **Geocoding API**, then queries the **Forecast API** to return:

- **Current weather** — temperature, wind speed and direction, weather code, day/night indicator.
- **Multi-day forecast** — up to 16 days, with daily max/min temperature, precipitation and weather code.

All errors are returned in a consistent format via `OutcomeDto` with a human-readable English message.

---

## Solution structure

```
WeatherMicroservice/
├── NuGet.config                          → forces nuget.org as the only package source
├── WeatherMicroservice.sln
│
├── OpenWeatherSrv/                       → single monolithic Web API project
│   ├── Program.cs                        → entry point, DI registration, Swagger
│   ├── Dto/                              → data transfer objects
│   ├── RestController/                   → HTTP layer (controller + REST handler)
│   └── Service/                          → business layer (proxy + handler + mapper + internal models)
│
└── Test/
    ├── RestControllerTest/
    │   └── Ft_OpenWeather.Tests/         → HTTP integration tests via WebApplicationFactory
    └── ServiceTest/
        └── WeatherService.Tests/         → direct service handler integration tests
```

---

## Layered architecture

Every request follows this chain, where each layer has a single, well-defined responsibility:

```
HTTP Request
    ↓
WeatherController          (RestController/Ft_OpenWeather/Rest/Facade/)
    ↓  delegates to
WeatherRestHandler         (RestController/Ft_OpenWeather/Rest/Handlers/)
    ↓  delegates to
WeatherService [Proxy]     (Service/WeatherService/Proxy/)
    ↓  delegates to
WeatherServiceHandler      (Service/WeatherService/Handler/)
    ↓  makes HTTP calls to
Open-Meteo API             (geocoding + forecast)
    ↓  response mapped by
WeatherMapper              (Service/WeatherService/Mapper/)
    ↓
HTTP Response
```

### Dto

Folder `OpenWeatherSrv/Dto/`

| File | Purpose |
|------|---------|
| `Common/OutcomeDto.cs` | Error response wrapper. Contains only `ErrorMessage`. Used on 400 and 404. |
| `Request/WeatherCurrentRequestDto.cs` | Input for current weather: `City` (string). |
| `Request/WeatherForecastRequestDto.cs` | Input for forecast: `City` (string) + `Days` (int, default 7). |
| `Response/WeatherCurrentDto.cs` | Current weather output: city, country, coordinates, temperature, wind speed, wind direction, day/night, weather code, description. |
| `Response/WeatherForecastDto.cs` | Forecast output: city, country + list of `WeatherForecastDayDto`. |
| `Response/WeatherForecastDayDto.cs` | Single day data: date, max/min temperature, precipitation, weather code, description. |

---

### RestController

Folder `OpenWeatherSrv/RestController/Ft_OpenWeather/`

**`Rest/Facade/WeatherController.cs`**  
ASP.NET Core controller. Extremely thin layer: receives the request, calls the RestHandler, returns the result. Contains no logic.  
Method prefix: `Rstf`.

**`Rest/Handlers/IWeatherRestHandler.cs` / `WeatherRestHandler.cs`**  
Handles exceptions and maps them to the correct HTTP status codes:
- `ArgumentException` → **400 BadRequest** + `OutcomeDto`
- `InvalidOperationException` → **404 NotFound** + `OutcomeDto`
- Success → **200 OK** + data returned directly (no wrapper)

Method prefix: `Rsth`.

**`Extensions/OpenWeatherExtensions.cs`**  
Extension method `AddOpenWeatherServices()` called from `Program.cs`. Registers all services into the DI container in one place.

---

### Service

Folder `OpenWeatherSrv/Service/WeatherService/`

**`Proxy/IWeatherService.cs` / `WeatherService.cs`**  
Service layer facade exposed to the RestController. Aggregates calls to the underlying handlers.  
Method prefix: `Svcf`.

**`Handler/IWeatherServiceHandler.cs` / `WeatherServiceHandler.cs`**  
Contains the business logic:
1. Validates the city name (not empty).
2. Calls the **Geocoding API** to resolve city → latitude/longitude.
3. Builds the correct URL for the **Forecast API**.
4. Calls the Forecast API via `IHttpClientFactory`.
5. Passes the internal models to `WeatherMapper`.

Method prefix: `Svch`.

**`Mapper/WeatherMapper.cs`**  
Static class with pure mapping methods (no state). Converts Open-Meteo internal models into application DTOs. Separates mapping logic from the handler, keeping the code testable and readable.

**`Mapper/WeatherCodeDescriptions.cs`**  
Static dictionary that maps WMO codes (0–99) returned by Open-Meteo into human-readable descriptions (e.g. `3` → `"Overcast"`, `63` → `"Moderate rain"`). Placed in Mapper because it is a pure value translation with no business logic.

**`Internal/`**  
Classes marked `internal` that mirror exactly the JSON structure returned by Open-Meteo. Never exposed outside the service layer.

| File | JSON source |
|------|------------|
| `GeocodingResponseModel.cs` | Geocoding response root (`{ "results": [...] }`) |
| `GeocodingResultModel.cs` | Single city entry in the geocoding result |
| `ForecastResponseModel.cs` | Forecast response root (`current_weather` + `daily`) |
| `CurrentWeatherModel.cs` | `current_weather` block in the Forecast response |
| `DailyForecastModel.cs` | `daily` block with parallel arrays for each variable |

---

## Exposed endpoints

The Swagger UI is available at application startup in Development environment at the root address: `http://localhost:{port}/`

### GET `/api/weather/current`

Returns current weather for the specified city.

**Query parameters**

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `city` | string | Yes | City name (e.g. `Rome`, `Milan`) |

**Response 200 OK**
```json
{
  "city": "Rome",
  "country": "Italy",
  "latitude": 41.89193,
  "longitude": 12.51133,
  "temperature": 17.4,
  "temperatureUnit": "°C",
  "windspeed": 5.2,
  "windspeedUnit": "km/h",
  "winddirection": 326.0,
  "isDay": false,
  "weatherCode": 3,
  "weatherDescription": "Overcast",
  "time": "2026-04-14T20:45:00"
}
```

**Response 404 NotFound** (city not found)
```json
{ "errorMessage": "City 'XYZ' not found." }
```

**Response 400 BadRequest** (empty city)
```json
{ "errorMessage": "City name cannot be empty." }
```

---

### GET `/api/weather/forecast`

Returns daily weather forecast for the specified city.

**Query parameters**

| Parameter | Type | Required | Default | Description |
|-----------|------|----------|---------|-------------|
| `city` | string | Yes | — | City name |
| `days` | int | No | `7` | Number of days (1–16). Values outside this range are clamped automatically. |

**Response 200 OK**
```json
{
  "city": "Rome",
  "country": "Italy",
  "dailyForecasts": [
    {
      "date": "2026-04-14",
      "maxTemperature": 21.0,
      "minTemperature": 12.5,
      "precipitationSum": 0.0,
      "weatherCode": 2,
      "weatherDescription": "Partly cloudy"
    }
  ]
}
```

---

## Open-Meteo data source

The API URLs, query parameters and JSON response structure were sourced from the **official Open-Meteo documentation**, publicly available at:

| Resource | URL |
|----------|-----|
| Forecast API documentation | `https://open-meteo.com/en/docs` |
| Geocoding API documentation | `https://open-meteo.com/en/docs/geocoding-api` |
| WMO weather code table | `https://open-meteo.com/en/docs` → "WMO Weather interpretation codes" section |

**Verifications performed before build:**  
The actual JSON responses were compared against the `Internal/` models during development:
- The field is named `weathercode` (no underscore) in both `current_weather` and the `daily` block.
- The `current_weather` block also includes `winddirection` (degrees 0–360) and `is_day` (0/1), both added to the model after verification against real API responses.

> **Note:** Open-Meteo is an evolving API. Always check the official documentation before going to production for any changes to parameter names or newly available variables.

---

## Tests

### `Test/RestControllerTest/Ft_OpenWeather.Tests/`

**HTTP integration tests** that boot the full ASP.NET Core pipeline in memory via `WebApplicationFactory<Program>`. Requests reach the real controller and travel through all layers down to Open-Meteo.

| Test | What it verifies |
|------|-----------------|
| `Should_Get_CurrentWeather_Successfully` | 200 OK + populated data for a valid city |
| `Should_Return_NotFound_For_Unknown_City` | 404 + `OutcomeDto` with message for non-existent city |
| `Should_Return_BadRequest_For_Empty_City` | 400 + `OutcomeDto` for empty city name |
| `Should_Get_Forecast_With_Requested_Days` | 200 OK + correct number of days |
| `Should_Get_Forecast_With_Default_7_Days` | Default 7 days when `days` is omitted |
| `Should_Clamp_Forecast_Days_To_Maximum_16` | Clamping to 16 days for values > 16 |
| `Should_Return_NotFound_For_Unknown_City_In_Forecast` | 404 + `OutcomeDto` in forecast |

### `Test/ServiceTest/WeatherService.Tests/`

**Service handler integration tests** that instantiate `WeatherServiceHandler` directly with a `SimpleHttpClientFactory` (minimal `HttpClient` wrapper) and `NullLogger`. They verify geocoding + HTTP call + mapping independently from the controller HTTP stack.

| Test | What it verifies |
|------|-----------------|
| `Should_Fetch_CurrentWeather_For_Valid_City` | Populated data for a valid city |
| `Should_Throw_InvalidOperationException_For_Unknown_City` | Correct exception for non-existent city |
| `Should_Throw_ArgumentException_For_Empty_City` | Exception thrown before any HTTP call |
| `Should_Fetch_Forecast_For_Valid_City` | Correct day count + populated descriptions |
| `Should_Clamp_Forecast_Days_When_Exceeding_Maximum` | Clamping to 16 days |
| `Should_Throw_InvalidOperationException_For_Unknown_City_In_Forecast` | Correct exception in forecast |

---

## How to improve the microservice

### 1. In-memory cache
Add `IMemoryCache` to avoid calling Open-Meteo repeatedly for the same city within a short time window (e.g. 15-minute TTL for current weather, 1 hour for forecast).

```csharp
services.AddMemoryCache();
```

### 2. Input validation with FluentValidation
Replace the manual checks in `WeatherServiceHandler` with declarative validators via the `FluentValidation.AspNetCore` package (MIT).

### 3. HTTP resilience with Polly
Add automatic retry and circuit breaker for Open-Meteo calls via `Microsoft.Extensions.Http.Resilience` (MIT), natively integrated in .NET 8.

```csharp
services.AddHttpClient()
        .AddStandardResilienceHandler();
```

### 4. Additional forecast variables
Open-Meteo provides dozens of extra variables (humidity, UV index, wind gusts, etc.). Simply add the parameters to the URL, the fields to the `Internal/` models and to the response DTOs.

### 5. Multi-city parallel endpoint
Add a `GET /api/weather/multi-current?cities=Rome,Milan,Naples` endpoint that resolves cities in parallel using `Task.WhenAll` and returns a list.

### 6. Unit of measure support
Add an optional `unit=fahrenheit` parameter that appends `&temperature_unit=fahrenheit` to the Open-Meteo API URL.

### 7. Structured logging with Serilog
Replace the default logger with `Serilog` (Apache 2.0) for structured JSON logging, useful for centralising logs on systems like Seq or Elasticsearch.

---

## How to build a UI

The microservice exposes a standard REST API, so any frontend technology can consume it.

### Option A — Blazor WebAssembly (same .NET ecosystem)
Add a Blazor project to the solution. The client calls the microservice endpoints directly via `HttpClient`. Ideal if you want to stay within the C# world.

```
WeatherMicroservice.sln
├── OpenWeatherSrv/       ← backend (already present)
└── OpenWeatherUI/        ← new Blazor WASM project
```

### Option B — React or Vue (standalone frontend)
Create an independent JavaScript/TypeScript application that:
1. Shows a search field for the city name.
2. Calls `GET /api/weather/current?city={input}` and `GET /api/weather/forecast?city={input}&days=7`.
3. Displays the data in cards with weather icons mapped to WMO codes.

Enable CORS in the microservice to allow cross-origin requests:

```csharp
// Program.cs
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:3000").AllowAnyMethod().AllowAnyHeader()));

app.UseCors();
```

### Option C — Razor Pages dashboard
Add Razor Pages directly to the `OpenWeatherSrv` project. Pages call the services via DI (without going through HTTP), making the application full-stack in a single project.

---

*Weather data provided by [Open-Meteo](https://open-meteo.com) — free, open source, no API key required.*
