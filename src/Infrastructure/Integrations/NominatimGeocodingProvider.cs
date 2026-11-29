using System.Net.Http.Json;
using Application.Integrations;
using Microsoft.Extensions.Options;

namespace Infrastructure.Integrations;

public sealed class NominatimGeocodingProvider : IGeocodingProvider
{
    private readonly HttpClient _http;
    public NominatimGeocodingProvider(HttpClient http, IOptions<MappingOptions> options)
    {
        _http = http;
        _http.BaseAddress = new Uri("https://nominatim.openstreetmap.org/");
        _http.DefaultRequestHeaders.UserAgent.ParseAdd(options.Value.UserAgent);
    }

    public async Task<GeoLocation?> GeocodeAsync(string address, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(address)) throw new ArgumentException("Address is required.", nameof(address));
        var results = await _http.GetFromJsonAsync<List<NominatimResult>>(
            $"search?format=jsonv2&limit=1&q={Uri.EscapeDataString(address)}", cancellationToken);
        var item = results?.FirstOrDefault();
        if (item is null || !double.TryParse(item.lat, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var lat)
            || !double.TryParse(item.lon, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var lon)) return null;
        return new GeoLocation(lat, lon, item.display_name ?? address);
    }

    private sealed class NominatimResult { public string? lat { get; set; } public string? lon { get; set; } public string? display_name { get; set; } }
}
