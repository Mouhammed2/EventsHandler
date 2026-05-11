using Microsoft.AspNetCore.Mvc;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;
using Eventhandler.Features.Client.Services;

namespace Eventhandler.Features.Client.Controllers;

[ApiController]
[Route("api/eventhandler/client/notifications")]
[Produces("application/json")]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _notificationService;
    private readonly ILogger<NotificationController> _logger;

    public NotificationController(INotificationService notificationService, ILogger<NotificationController> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<ApiResponseDto<List<NotificationDto>>>> GetUserNotifications(
        string userId,
        [FromQuery] bool? isRead = null,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null)
    {
        try
        {
            var result = await _notificationService.GetUserNotificationsAsync(userId, isRead, page, pageSize);
            return Ok(ApiResponseDto<List<NotificationDto>>.Ok(result, "Notifications récupérées"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des notifications");
            return StatusCode(500, ApiResponseDto<List<NotificationDto>>.Fail("Erreur interne"));
        }
    }

    [HttpGet("user/{userId}/unread-count")]
    public async Task<ActionResult<ApiResponseDto<int>>> GetUnreadCount(string userId)  // ✅ string userId
    {
        try
        {
            var result = await _notificationService.GetUnreadCountAsync(userId);
            return Ok(ApiResponseDto<int>.Ok(result, "Nombre de notifications non lues"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du comptage");
            return StatusCode(500, ApiResponseDto<int>.Fail("Erreur interne"));
        }
    }

    [HttpPut("{notificationId}/read")]
    public async Task<ActionResult<ApiResponseDto<bool>>> MarkAsRead(int notificationId, [FromQuery] string userId)  // ✅ string userId
    {
        try
        {
            await _notificationService.MarkAsReadAsync(notificationId, userId);
            return Ok(ApiResponseDto<bool>.Ok(true, "Notification marquée comme lue"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du marquage");
            return StatusCode(500, ApiResponseDto<bool>.Fail("Erreur interne"));
        }
    }

    [HttpPut("user/{userId}/read-all")]
    public async Task<ActionResult<ApiResponseDto<bool>>> MarkAllAsRead(string userId)  // ✅ string userId
    {
        try
        {
            await _notificationService.MarkAllAsReadAsync(userId);
            return Ok(ApiResponseDto<bool>.Ok(true, "Toutes les notifications marquées comme lues"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du marquage global");
            return StatusCode(500, ApiResponseDto<bool>.Fail("Erreur interne"));
        }
    }
}