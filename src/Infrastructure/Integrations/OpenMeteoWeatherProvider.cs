using System.Net.Http.Json;
using Application.Integrations;

namespace Infrastructure.Integrations;

public sealed class OpenMeteoWeatherProvider : IWeatherProvider
{
    private readonly HttpClient _http;
    public OpenMeteoWeatherProvider(HttpClient http) { _http = http; _http.BaseAddress = new Uri("https://api.open-meteo.com/"); }

    public async Task<WeatherSummary> GetCurrentAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        if (latitude is < -90 or > 90 || longitude is < -180 or > 180) throw new ArgumentOutOfRangeException(nameof(latitude), "Coordinates are outside valid ranges.");
        var data = await _http.GetFromJsonAsync<WeatherResponse>(
            $"v1/forecast?latitude={latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&longitude={longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&current=temperature_2m,precipitation,weather_code",
            cancellationToken) ?? throw new HttpRequestException("Weather provider returned an empty response.");
        var current = data.current;
        return new WeatherSummary(latitude, longitude, current?.temperature_2m, current?.precipitation,
            current?.weather_code is int code ? Describe(code) : null, DateTime.UtcNow);
    }

    private static string Describe(int code) => code switch
    {
        0 => "Clear", 1 or 2 => "Mainly clear or partly cloudy", 3 => "Overcast",
        45 or 48 => "Fog", 51 or 53 or 55 => "Drizzle", 61 or 63 or 65 => "Rain",
        71 or 73 or 75 => "Snow", 80 or 81 or 82 => "Rain showers", 95 or 96 or 99 => "Thunderstorm",
        _ => "Unknown conditions"
    };

    private sealed class WeatherResponse { public CurrentWeather? current { get; set; } }
    private sealed class CurrentWeather { public double? temperature_2m { get; set; } public double? precipitation { get; set; } public int? weather_code { get; set; } }
}
