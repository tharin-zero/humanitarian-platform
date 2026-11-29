namespace Application.Integrations;

public record EmailMessage(string To, string Subject, string Body);
public record SmsMessage(string To, string Body);
public record GeoLocation(double Latitude, double Longitude, string DisplayName);
public record WeatherSummary(double Latitude, double Longitude, double? TemperatureC, double? PrecipitationMm, string? Condition, DateTime RetrievedAtUtc);

public interface IEmailSender { Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default); }
public interface ISmsSender { Task SendAsync(SmsMessage message, CancellationToken cancellationToken = default); }
public interface IGeocodingProvider { Task<GeoLocation?> GeocodeAsync(string address, CancellationToken cancellationToken = default); }
public interface IWeatherProvider { Task<WeatherSummary> GetCurrentAsync(double latitude, double longitude, CancellationToken cancellationToken = default); }
