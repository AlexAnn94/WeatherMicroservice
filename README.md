# OpenWeather Microservice

Microservizio REST in **ASP.NET Core 8** che espone dati meteo in tempo reale attingendo all'API pubblica gratuita **Open-Meteo**.  
Non richiede chiavi API, non usa database e non ha dipendenze a pagamento.

---

## Indice

1. [Cosa fa](#cosa-fa)
2. [Struttura della solution](#struttura-della-solution)
3. [Architettura a layer](#architettura-a-layer)
   - [Dto](#dto)
   - [RestController](#restcontroller)
   - [Service](#service)
4. [Endpoint esposti](#endpoint-esposti)
5. [Fonte dei dati Open-Meteo](#fonte-dei-dati-open-meteo)
6. [Test](#test)
7. [Come migliorare il microservizio](#come-migliorare-il-microservizio)
8. [Come realizzare una UI](#come-realizzare-una-ui)

---

## Cosa fa

Il microservizio riceve il nome di una città, la risolve in coordinate geografiche tramite la **Geocoding API** di Open-Meteo, poi interroga la **Forecast API** per restituire:

- **Meteo attuale** — temperatura, velocità e direzione del vento, codice meteo, se è giorno o notte.
- **Previsioni multi-giorno** — fino a 16 giorni, con temperatura massima/minima, precipitazioni e codice meteo per ogni giorno.

Tutti gli errori vengono restituiti in modo uniforme tramite `OutcomeDto` con un messaggio leggibile in inglese.

---

## Struttura della solution

```
WeatherMicroservice/
├── NuGet.config                          → forza l'uso di nuget.org
├── WeatherMicroservice.sln
│
├── OpenWeatherSrv/                       → unico progetto Web API (monolitico)
│   ├── Program.cs                        → entry point, registrazione DI, Swagger
│   ├── Dto/                              → oggetti di trasferimento dati
│   ├── RestController/                   → layer HTTP (controller + handler REST)
│   └── Service/                          → layer di business (proxy + handler + mapper + modelli interni)
│
└── Test/
    ├── RestControllerTest/
    │   └── Ft_OpenWeather.Tests/         → test HTTP via WebApplicationFactory
    └── ServiceTest/
        └── WeatherService.Tests/         → test diretti sul service handler
```

---

## Architettura a layer

Il flusso di una chiamata segue questa catena, dove ogni layer ha una responsabilità precisa:

```
HTTP Request
    ↓
WeatherController          (RestController/Ft_OpenWeather/Rest/Facade/)
    ↓  delega a
WeatherRestHandler         (RestController/Ft_OpenWeather/Rest/Handlers/)
    ↓  delega a
WeatherService [Proxy]     (Service/WeatherService/Proxy/)
    ↓  delega a
WeatherServiceHandler      (Service/WeatherService/Handler/)
    ↓  chiama HTTP
Open-Meteo API             (geocoding + forecast)
    ↓  risposta mappata da
WeatherMapper              (Service/WeatherService/Mapper/)
    ↓
HTTP Response
```

### Dto

Cartella `OpenWeatherSrv/Dto/`

| File | Scopo |
|------|-------|
| `Common/OutcomeDto.cs` | Wrapper per le risposte di errore. Contiene solo `ErrorMessage`. Usato su 400 e 404. |
| `Request/WeatherCurrentRequestDto.cs` | Input per il meteo attuale: `City` (string). |
| `Request/WeatherForecastRequestDto.cs` | Input per le previsioni: `City` (string) + `Days` (int, default 7). |
| `Response/WeatherCurrentDto.cs` | Output meteo attuale: città, paese, coordinate, temperatura, vento, direzione vento, giorno/notte, codice meteo, descrizione. |
| `Response/WeatherForecastDto.cs` | Output previsioni: città, paese + lista di `WeatherForecastDayDto`. |
| `Response/WeatherForecastDayDto.cs` | Dati di un singolo giorno: data, temp. max/min, precipitazioni, codice meteo, descrizione. |

---

### RestController

Cartella `OpenWeatherSrv/RestController/Ft_OpenWeather/`

**`Rest/Facade/WeatherController.cs`**  
Controller ASP.NET Core. Strato sottilissimo: riceve la request, chiama il RestHandler, ritorna il risultato. Non contiene logica.  
Prefisso metodi: `Rstf`.

**`Rest/Handlers/IWeatherRestHandler.cs` / `WeatherRestHandler.cs`**  
Gestisce le eccezioni e le converte in HTTP status code corretti:
- `ArgumentException` → **400 BadRequest** + `OutcomeDto`
- `InvalidOperationException` → **404 NotFound** + `OutcomeDto`
- Successo → **200 OK** + dato diretto (senza wrapper)

Prefisso metodi: `Rsth`.

**`Extensions/OpenWeatherExtensions.cs`**  
Metodo di estensione `AddOpenWeatherServices()` chiamato da `Program.cs`. Registra tutti i servizi nel container DI in un unico posto.

---

### Service

Cartella `OpenWeatherSrv/Service/WeatherService/`

**`Proxy/IWeatherService.cs` / `WeatherService.cs`**  
Facciata del layer di servizio esposta al RestController. Aggrega le chiamate agli handler sottostanti.  
Prefisso metodi: `Svcf`.

**`Handler/IWeatherServiceHandler.cs` / `WeatherServiceHandler.cs`**  
Contiene la logica di business:
1. Valida il nome della città (non vuoto).
2. Chiama la **Geocoding API** per risolvere città → latitudine/longitudine.
3. Costruisce l'URL corretto per la **Forecast API**.
4. Chiama la Forecast API tramite `IHttpClientFactory`.
5. Passa i modelli interni al `WeatherMapper`.

Prefisso metodi: `Svch`.

**`Mapper/WeatherMapper.cs`**  
Classe statica con metodi di mapping puri (nessuno stato). Converte i modelli interni di Open-Meteo nei DTO applicativi. Separa la logica di mapping dall'handler, mantenendo il codice testabile e leggibile.

**`Mapper/WeatherCodeDescriptions.cs`**  
Dizionario statico che mappa i codici WMO (0–99) restituiti da Open-Meteo in descrizioni leggibili (es. `3` → `"Overcast"`, `63` → `"Moderate rain"`). Collocato nel Mapper perché è una pura traduzione di un valore in un altro.

**`Internal/`**  
Classi marcate `internal` che rispecchiano esattamente la struttura JSON restituita da Open-Meteo. Non vengono mai esposte fuori dal layer di servizio.

| File | JSON sorgente |
|------|--------------|
| `GeocodingResponseModel.cs` | Root della risposta Geocoding (`{ "results": [...] }`) |
| `GeocodingResultModel.cs` | Singola città nel risultato geocoding |
| `ForecastResponseModel.cs` | Root della risposta Forecast (`current_weather` + `daily`) |
| `CurrentWeatherModel.cs` | Blocco `current_weather` nella risposta Forecast |
| `DailyForecastModel.cs` | Blocco `daily` con array paralleli per ogni variabile |

---

## Endpoint esposti

La Swagger UI è disponibile all'avvio in ambiente Development all'indirizzo root: `http://localhost:{porta}/`

### GET `/api/weather/current`

Restituisce il meteo attuale per la città indicata.

**Query parameters**

| Parametro | Tipo | Obbligatorio | Descrizione |
|-----------|------|-------------|-------------|
| `city` | string | Sì | Nome della città (es. `Rome`, `Milan`) |

**Risposta 200 OK**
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

**Risposta 404 NotFound** (città non trovata)
```json
{ "errorMessage": "City 'XYZ' not found." }
```

**Risposta 400 BadRequest** (city vuota)
```json
{ "errorMessage": "City name cannot be empty." }
```

---

### GET `/api/weather/forecast`

Restituisce le previsioni meteo giornaliere per la città indicata.

**Query parameters**

| Parametro | Tipo | Obbligatorio | Default | Descrizione |
|-----------|------|-------------|---------|-------------|
| `city` | string | Sì | — | Nome della città |
| `days` | int | No | `7` | Numero di giorni (1–16). Valori fuori range vengono clampati automaticamente. |

**Risposta 200 OK**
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

## Fonte dei dati Open-Meteo

Le URL, i parametri delle query e la struttura JSON delle risposte sono stati ricavati dalla **documentazione ufficiale di Open-Meteo**, disponibile pubblicamente:

| Risorsa | URL |
|---------|-----|
| Documentazione Forecast API | `https://open-meteo.com/en/docs` |
| Documentazione Geocoding API | `https://open-meteo.com/en/docs/geocoding-api` |
| Tabella codici WMO (weathercode) | `https://open-meteo.com/en/docs` → sezione "WMO Weather interpretation codes" |

**Verifiche effettuate prima della build:**  
Le risposte JSON reali sono state confrontate con i modelli `Internal/` durante lo sviluppo:
- Il campo si chiama `weathercode` (senza underscore) sia in `current_weather` che nel blocco `daily`.
- Il blocco `current_weather` include anche `winddirection` (gradi 0–360) e `is_day` (0/1), entrambi aggiunti al modello dopo verifica.

> **Nota:** Open-Meteo è un'API in evoluzione. Prima di andare in produzione verificare sempre la documentazione ufficiale per eventuali cambi di parametri o nuove variabili disponibili.

---

## Test

### `Test/RestControllerTest/Ft_OpenWeather.Tests/`

Test di **integrazione HTTP** che avviano l'intera pipeline ASP.NET Core in memoria tramite `WebApplicationFactory<Program>`. Le chiamate arrivano al controller reale e attraversano tutti i layer fino a Open-Meteo.

| Test | Cosa verifica |
|------|--------------|
| `Should_Get_CurrentWeather_Successfully` | 200 OK + dati popolati per città valida |
| `Should_Return_NotFound_For_Unknown_City` | 404 + `OutcomeDto` con messaggio per città inesistente |
| `Should_Return_BadRequest_For_Empty_City` | 400 + `OutcomeDto` per city vuota |
| `Should_Get_Forecast_With_Requested_Days` | 200 OK + numero corretto di giorni |
| `Should_Get_Forecast_With_Default_7_Days` | Default 7 giorni quando `days` è omesso |
| `Should_Clamp_Forecast_Days_To_Maximum_16` | Clamping a 16 giorni per valori > 16 |
| `Should_Return_NotFound_For_Unknown_City_In_Forecast` | 404 + `OutcomeDto` nel forecast |

### `Test/ServiceTest/WeatherService.Tests/`

Test di **integrazione del service handler** che istanziano direttamente `WeatherServiceHandler` con un `SimpleHttpClientFactory` (wrapper minimale di `HttpClient`) e `NullLogger`. Verificano geocoding + chiamata HTTP + mapping indipendentemente dallo stack HTTP del controller.

| Test | Cosa verifica |
|------|--------------|
| `Should_Fetch_CurrentWeather_For_Valid_City` | Dati popolati per città valida |
| `Should_Throw_InvalidOperationException_For_Unknown_City` | Eccezione corretta per città inesistente |
| `Should_Throw_ArgumentException_For_Empty_City` | Eccezione prima della chiamata HTTP |
| `Should_Fetch_Forecast_For_Valid_City` | Numero di giorni corretto + descrizioni popolate |
| `Should_Clamp_Forecast_Days_When_Exceeding_Maximum` | Clamping a 16 giorni |
| `Should_Throw_InvalidOperationException_For_Unknown_City_In_Forecast` | Eccezione corretta nel forecast |

---

## Come migliorare il microservizio

### 1. Cache in memoria
Aggiungere `IMemoryCache` per evitare di richiamare Open-Meteo per la stessa città più volte nello stesso arco temporale (es. TTL di 15 minuti per il meteo attuale, 1 ora per il forecast).

```csharp
services.AddMemoryCache();
```

### 2. Validazione input con FluentValidation
Sostituire i controlli manuali in `WeatherServiceHandler` con validatori dichiarativi tramite il pacchetto `FluentValidation.AspNetCore` (MIT).

### 3. Resilienza HTTP con Polly
Aggiungere retry automatico e circuit breaker sulle chiamate a Open-Meteo tramite `Microsoft.Extensions.Http.Resilience` (MIT), integrato nativamente in .NET 8.

```csharp
services.AddHttpClient()
        .AddStandardResilienceHandler();
```

### 4. Variabili aggiuntive dal forecast
Open-Meteo offre decine di variabili extra (umidità, indice UV, velocità raffiche di vento, ecc.). Basta aggiungere i parametri all'URL, i campi ai modelli `Internal/` e ai DTO di risposta.

### 5. Endpoint per più città in parallelo
Aggiungere un endpoint `GET /api/weather/multi-current?cities=Rome,Milan,Naples` che risolve le città in parallelo con `Task.WhenAll` e restituisce una lista.

### 6. Supporto unità di misura
Aggiungere un parametro opzionale `unit=fahrenheit` che passa `&temperature_unit=fahrenheit` all'API di Open-Meteo.

### 7. Logging strutturato con Serilog
Sostituire il logger di default con `Serilog` (Apache 2.0) per log strutturati in JSON, utili per centralizzare i log su sistemi come Seq o Elasticsearch.

---

## Come realizzare una UI

Il microservizio espone una REST API standard, quindi qualsiasi tecnologia frontend può consumarla.

### Opzione A — Blazor WebAssembly (stesso ecosistema .NET)
Aggiungere un progetto Blazor alla solution. Il client chiama direttamente gli endpoint del microservizio tramite `HttpClient`. Ideale se si vuole restare nel mondo C#.

```
WeatherMicroservice.sln
├── OpenWeatherSrv/       ← backend (già presente)
└── OpenWeatherUI/        ← nuovo progetto Blazor WASM
```

### Opzione B — React o Vue (frontend separato)
Creare un'applicazione JavaScript/TypeScript indipendente che:
1. Mostra un campo di ricerca per la città.
2. Chiama `GET /api/weather/current?city={input}` e `GET /api/weather/forecast?city={input}&days=7`.
3. Visualizza i dati in card con icone meteo mappate sui codici WMO.

Abilitare CORS nel microservizio per permettere le chiamate cross-origin:

```csharp
// Program.cs
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:3000").AllowAnyMethod().AllowAnyHeader()));

app.UseCors();
```

### Opzione C — Dashboard con Razor Pages
Aggiungere Razor Pages direttamente al progetto `OpenWeatherSrv`. Le pagine chiamano i servizi tramite DI (senza passare per HTTP), rendendo l'applicazione full-stack in un unico progetto.

---

*Dati meteo forniti da [Open-Meteo](https://open-meteo.com) — gratuito, open source, senza API key.*
