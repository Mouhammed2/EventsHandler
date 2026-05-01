using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;

namespace Eventhandler.Features.Client.Services;

public interface INotificationService
{
    Task<List<NotificationDto>> GetUserNotificationsAsync(string userId, bool? isRead = null, int? page = null, int? pageSize = null);
    Task<int> GetUnreadCountAsync(string userId);
    Task MarkAsReadAsync(int notificationId, string userId);
    Task MarkAllAsReadAsync(string userId);
    Task<NotificationDto> CreateNotificationAsync(string userId, string title, string message, string type);
}
