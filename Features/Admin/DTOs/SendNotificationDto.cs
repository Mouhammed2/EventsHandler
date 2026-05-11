namespace Eventhandler.Features.Admin.DTOs;

public class SendNotificationDto
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "INFO"; // INFO, EVENT, ALERT, PROMO
    public int? ReferenceId { get; set; }
    public string? ReferenceType { get; set; }
}

public class BroadcastNotificationDto
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "INFO";
    public string? TargetUserIds { get; set; } // JSON array of user IDs (null = all clients)
    public int? ReferenceId { get; set; }
    public string? ReferenceType { get; set; }
}

public class NotificationSentResponseDto
{
    public int SentCount { get; set; }
    public List<string> FailedUserIds { get; set; } = new();
    public string Message { get; set; } = string.Empty;
}
