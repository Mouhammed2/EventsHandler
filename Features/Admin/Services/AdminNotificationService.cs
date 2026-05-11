using Eventhandler.Data;
using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Eventhandler.Features.Admin.Services;

public class AdminNotificationService : IAdminNotificationService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AdminNotificationService> _logger;

    public AdminNotificationService(ApplicationDbContext context, ILogger<AdminNotificationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<NotificationSentResponseDto> SendNotificationToUserAsync(string userId, SendNotificationDto dto)
    {
        try
        {
            // Check if user exists and has enabled notifications
            var preferences = await _context.UserPreferences
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (preferences != null && !preferences.PushNotifications)
            {
                return new NotificationSentResponseDto
                {
                    SentCount = 0,
                    Message = "User has disabled notifications"
                };
            }

            var notification = new Notification
            {
                UserId = userId,
                UserType = "CLIENT",
                Title = dto.Title,
                Content = dto.Message,
                Type = dto.Type,
                CreatedAt = DateTime.UtcNow,
                SentAt = DateTime.UtcNow,
                ReferenceId = dto.ReferenceId,
                ReferenceType = dto.ReferenceType
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Notification sent to user {UserId}: {Title}", userId, dto.Title);

            return new NotificationSentResponseDto
            {
                SentCount = 1,
                Message = "Notification sent successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending notification to user {UserId}", userId);
            return new NotificationSentResponseDto
            {
                SentCount = 0,
                FailedUserIds = new List<string> { userId },
                Message = $"Error: {ex.Message}"
            };
        }
    }

    public async Task<NotificationSentResponseDto> BroadcastToAllClientsAsync(BroadcastNotificationDto dto)
    {
        try
        {
            // Get all client user IDs who have enabled notifications
            var clientUserIds = await _context.UserProfiles
                .Where(u => u.Role == UserRole.CLIENT)
                .Where(u => !_context.UserPreferences.Any(p => p.UserId == u.UserId && !p.PushNotifications))
                .Select(u => u.UserId)
                .ToListAsync();

            return await SendNotificationsToUsers(clientUserIds, dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting notification to all clients");
            return new NotificationSentResponseDto
            {
                SentCount = 0,
                Message = $"Error: {ex.Message}"
            };
        }
    }

    public async Task<NotificationSentResponseDto> BroadcastToSpecificUsersAsync(BroadcastNotificationDto dto)
    {
        try
        {
            if (string.IsNullOrEmpty(dto.TargetUserIds))
            {
                return new NotificationSentResponseDto
                {
                    SentCount = 0,
                    Message = "No target users specified"
                };
            }

            var targetUserIds = JsonSerializer.Deserialize<List<string>>(dto.TargetUserIds);
            if (targetUserIds == null || targetUserIds.Count == 0)
            {
                return new NotificationSentResponseDto
                {
                    SentCount = 0,
                    Message = "No target users specified"
                };
            }

            return await SendNotificationsToUsers(targetUserIds, dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting notification to specific users");
            return new NotificationSentResponseDto
            {
                SentCount = 0,
                Message = $"Error: {ex.Message}"
            };
        }
    }

    private async Task<NotificationSentResponseDto> SendNotificationsToUsers(List<string> userIds, BroadcastNotificationDto dto)
    {
        var sentCount = 0;
        var failedUserIds = new List<string>();
        var notifications = new List<Notification>();

        foreach (var userId in userIds)
        {
            try
            {
                var notification = new Notification
                {
                    UserId = userId,
                    UserType = "CLIENT",
                    Title = dto.Title,
                    Content = dto.Message,
                    Type = dto.Type,
                    CreatedAt = DateTime.UtcNow,
                    SentAt = DateTime.UtcNow,
                    ReferenceId = dto.ReferenceId,
                    ReferenceType = dto.ReferenceType
                };

                notifications.Add(notification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error preparing notification for user {UserId}", userId);
                failedUserIds.Add(userId);
            }
        }

        if (notifications.Count > 0)
        {
            try
            {
                _context.Notifications.AddRange(notifications);
                await _context.SaveChangesAsync();
                sentCount = notifications.Count;
                _logger.LogInformation("Broadcasted notification to {Count} users: {Title}", sentCount, dto.Title);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving batch notifications");
                failedUserIds.AddRange(notifications.Select(n => n.UserId));
            }
        }

        return new NotificationSentResponseDto
        {
            SentCount = sentCount,
            FailedUserIds = failedUserIds,
            Message = $"Notification sent to {sentCount} users" + (failedUserIds.Count > 0 ? $", {failedUserIds.Count} failed" : "")
        };
    }

    public async Task NotifyUsersAboutNewEventAsync(int eventId, string eventTitle, string? category = null)
    {
        try
        {
            // Get users who have enabled new event alerts and match the category preference
            var query = _context.UserProfiles
                .Where(u => u.Role == UserRole.CLIENT)
                .Where(u => !_context.UserPreferences.Any(p => p.UserId == u.UserId && !p.NewEventAlerts));

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(u => !_context.UserPreferences.Any(p => 
                    p.UserId == u.UserId && 
                    !string.IsNullOrEmpty(p.PreferredCategories) &&
                    !p.PreferredCategories.Contains(category)));
            }

            var userIds = await query.Select(u => u.UserId).ToListAsync();

            var dto = new BroadcastNotificationDto
            {
                Title = "Nouvel événement disponible !",
                Message = $"Un nouvel événement '{eventTitle}' a été publié. Découvrez-le maintenant !",
                Type = "EVENT",
                ReferenceId = eventId,
                ReferenceType = "EVENT",
                TargetUserIds = JsonSerializer.Serialize(userIds)
            };

            await BroadcastToSpecificUsersAsync(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error notifying users about new event {EventId}", eventId);
        }
    }

    public async Task NotifyUsersAboutEventUpdateAsync(int eventId, string eventTitle, string updateType)
    {
        try
        {
            // Get users who have favorited this event and enabled updates
            var favoritedUserIds = await _context.Favorites
                .Where(f => f.EventId == eventId)
                .Where(f => !_context.UserPreferences.Any(p => p.UserId == f.UserId && !p.FavoriteEventUpdates))
                .Select(f => f.UserId)
                .Distinct()
                .ToListAsync();

            if (favoritedUserIds.Count == 0)
                return;

            var dto = new BroadcastNotificationDto
            {
                Title = "Mise à jour d'événement",
                Message = $"L'événement '{eventTitle}' a été modifié ({updateType}). Consultez les changements !",
                Type = "EVENT",
                ReferenceId = eventId,
                ReferenceType = "EVENT",
                TargetUserIds = JsonSerializer.Serialize(favoritedUserIds)
            };

            await BroadcastToSpecificUsersAsync(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error notifying users about event update {EventId}", eventId);
        }
    }
}
