using Eventhandler.Features.Admin.DTOs;

namespace Eventhandler.Features.Admin.Services;

public interface IAdminNotificationService
{
    Task<NotificationSentResponseDto> SendNotificationToUserAsync(string userId, SendNotificationDto dto);
    Task<NotificationSentResponseDto> BroadcastToAllClientsAsync(BroadcastNotificationDto dto);
    Task<NotificationSentResponseDto> BroadcastToSpecificUsersAsync(BroadcastNotificationDto dto);
    Task NotifyUsersAboutNewEventAsync(int eventId, string eventTitle, string? category = null);
    Task NotifyUsersAboutEventUpdateAsync(int eventId, string eventTitle, string updateType);
}
