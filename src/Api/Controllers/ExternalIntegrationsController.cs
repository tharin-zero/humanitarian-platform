using Api.Security;
using Application.Integrations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/integrations")]
public sealed class ExternalIntegrationsController : ControllerBase
{
    private readonly IEmailSender _email;
    private readonly ISmsSender _sms;
    private readonly IGeocodingProvider _geocoding;
    private readonly IWeatherProvider _weather;

    public ExternalIntegrationsController(IEmailSender email, ISmsSender sms, IGeocodingProvider geocoding, IWeatherProvider weather)
    { _email = email; _sms = sms; _geocoding = geocoding; _weather = weather; }

    [HttpPost("email/test")]
    [Authorize(Policy = SecurityPolicies.AdminOnly)]
    public async Task<IActionResult> SendTestEmail([FromBody] SendEmailRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.To) || string.IsNullOrWhiteSpace(request.Subject) || string.IsNullOrWhiteSpace(request.Body))
            return BadRequest(new { message = "Recipient, subject and body are required." });
        try { await _email.SendAsync(new EmailMessage(request.To, request.Subject, request.Body), cancellationToken); return Ok(new { message = "Email accepted by the configured provider." }); }
        catch (InvalidOperationException ex) { return StatusCode(503, new { message = ex.Message }); }
        catch (HttpRequestException ex) { return StatusCode(502, new { message = ex.Message }); }
    }

    [HttpPost("sms/test")]
    [Authorize(Policy = SecurityPolicies.AdminOnly)]
    public async Task<IActionResult> SendTestSms([FromBody] SendSmsRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.To) || string.IsNullOrWhiteSpace(request.Body))
            return BadRequest(new { message = "Recipient and body are required." });
        try { await _sms.SendAsync(new SmsMessage(request.To, request.Body), cancellationToken); return Ok(new { message = "SMS accepted by the configured provider." }); }
        catch (InvalidOperationException ex) { return StatusCode(503, new { message = ex.Message }); }
        catch (HttpRequestException ex) { return StatusCode(502, new { message = ex.Message }); }
    }

    [HttpGet("geocode")]
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
    public async Task<IActionResult> Geocode([FromQuery] string address, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(address)) return BadRequest(new { message = "Address is required." });
        try
        {
            var result = await _geocoding.GeocodeAsync(address, cancellationToken);
            return result is null ? NotFound(new { message = "No matching location was found." }) : Ok(result);
        }
        catch (HttpRequestException ex) { return StatusCode(502, new { message = ex.Message }); }
    }

    [HttpGet("weather/current")]
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
    public async Task<IActionResult> CurrentWeather([FromQuery] double latitude, [FromQuery] double longitude, CancellationToken cancellationToken)
    {
        try { return Ok(await _weather.GetCurrentAsync(latitude, longitude, cancellationToken)); }
        catch (ArgumentOutOfRangeException ex) { return BadRequest(new { message = ex.Message }); }
        catch (HttpRequestException ex) { return StatusCode(502, new { message = ex.Message }); }
    }

    public sealed record SendEmailRequest(string To, string Subject, string Body);
    public sealed record SendSmsRequest(string To, string Body);
}
