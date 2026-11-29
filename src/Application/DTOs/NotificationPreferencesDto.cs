namespace Application.DTOs;

public sealed record NotificationPreferencesDto(
    bool EmailEnabled,
    bool SmsEnabled,
    bool HasPhoneNumber);

public sealed record UpdateNotificationPreferencesDto(
    bool EmailEnabled,
    bool SmsEnabled);

public sealed record UpdateNotificationPhoneDto(string? PhoneNumber);
