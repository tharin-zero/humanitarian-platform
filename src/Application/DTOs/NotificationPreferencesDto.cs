namespace Application.DTOs;

public sealed record NotificationPreferencesDto(
    bool EmailEnabled,
    bool SmsEnabled,
    bool HasPhoneNumber,
    bool RequestStatusEnabled = true);

public sealed record UpdateNotificationPreferencesDto(
    bool EmailEnabled,
    bool SmsEnabled,
    bool RequestStatusEnabled = true);

public sealed record UpdateNotificationPhoneDto(string? PhoneNumber);
