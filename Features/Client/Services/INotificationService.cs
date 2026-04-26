using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;

namespace Eventhandler.Features.Client.Services;

public interface INotificationService
{
    Task<List<NotificationDto>> GetUserNotificationsAsync(int userId, bool? isRead = null, int? page = null, int? pageSize = null);
    Task<int> GetUnreadCountAsync(int userId);
    Task MarkAsReadAsync(int notificationId, int userId);
    Task MarkAllAsReadAsync(int userId);
    Task<NotificationDto> CreateNotificationAsync(int userId, string title, string message, string type);
}
