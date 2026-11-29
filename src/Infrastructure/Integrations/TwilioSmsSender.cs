using System.Net.Http.Headers;
using System.Text;
using Application.Integrations;
using Microsoft.Extensions.Options;

namespace Infrastructure.Integrations;

public sealed class TwilioSmsSender : ISmsSender
{
    private readonly HttpClient _http;
    private readonly TwilioOptions _options;
    public TwilioSmsSender(HttpClient http, IOptions<TwilioOptions> options) { _http = http; _options = options.Value; }

    public async Task SendAsync(SmsMessage message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.AccountSid) || string.IsNullOrWhiteSpace(_options.AuthToken) || string.IsNullOrWhiteSpace(_options.FromNumber))
            throw new InvalidOperationException("SMS integration is not configured. Set Integrations:Twilio settings.");
        var url = $"https://api.twilio.com/2010-04-01/Accounts/{Uri.EscapeDataString(_options.AccountSid)}/Messages.json";
        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_options.AccountSid}:{_options.AuthToken}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", token);
        request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["To"] = message.To, ["From"] = _options.FromNumber, ["Body"] = message.Body
        });
        using var response = await _http.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var detail = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException($"SMS provider returned {(int)response.StatusCode}: {detail}");
        }
    }
}
