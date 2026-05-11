using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Features.Admin.Services;
using Eventhandler.Middleware;
using Eventhandler.Models.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Eventhandler.Features.Admin.Controllers;

[ApiController]
[Route("api/eventhandler/admin/notifications")]
[Produces("application/json")]
public class AdminNotificationController : ControllerBase
{
    private readonly IAdminNotificationService _notificationService;
    private readonly ILogger<AdminNotificationController> _logger;
    private readonly CurrentUser _currentUser;

    public AdminNotificationController(IAdminNotificationService notificationService, ILogger<AdminNotificationController> logger, CurrentUser currentUser)
    {
        _notificationService = notificationService;
        _logger = logger;
        _currentUser = currentUser;
    }

    // ===== SEND NOTIFICATION TO SPECIFIC USER =====
    [HttpPost("send-to-user/{userId}")]
    public async Task<ActionResult<ApiResponseDto<NotificationSentResponseDto>>> SendToUser(
        string userId,
        [FromBody] SendNotificationDto dto)
    {
        try
        {
            var adminId = _currentUser.Id;
            if (string.IsNullOrEmpty(adminId))
                return Unauthorized(ApiResponseDto<NotificationSentResponseDto>.Fail("Admin authentication required"));

            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Message))
                return BadRequest(ApiResponseDto<NotificationSentResponseDto>.Fail("Title and message are required"));

            var result = await _notificationService.SendNotificationToUserAsync(userId, dto);
            return Ok(ApiResponseDto<NotificationSentResponseDto>.Ok(result, result.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending notification to user {UserId}", userId);
            return StatusCode(500, ApiResponseDto<NotificationSentResponseDto>.Fail("Internal error"));
        }
    }

    // ===== BROADCAST TO ALL CLIENTS =====
    [HttpPost("broadcast")]
    public async Task<ActionResult<ApiResponseDto<NotificationSentResponseDto>>> BroadcastToAll(
        [FromBody] BroadcastNotificationDto dto)
    {
        try
        {
            var adminId = _currentUser.Id;
            if (string.IsNullOrEmpty(adminId))
                return Unauthorized(ApiResponseDto<NotificationSentResponseDto>.Fail("Admin authentication required"));

            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Message))
                return BadRequest(ApiResponseDto<NotificationSentResponseDto>.Fail("Title and message are required"));

            var result = await _notificationService.BroadcastToAllClientsAsync(dto);
            return Ok(ApiResponseDto<NotificationSentResponseDto>.Ok(result, result.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting notification");
            return StatusCode(500, ApiResponseDto<NotificationSentResponseDto>.Fail("Internal error"));
        }
    }

    // ===== BROADCAST TO SPECIFIC USERS =====
    [HttpPost("broadcast-to-users")]
    public async Task<ActionResult<ApiResponseDto<NotificationSentResponseDto>>> BroadcastToSpecificUsers(
        [FromBody] BroadcastNotificationDto dto)
    {
        try
        {
            var adminId = _currentUser.Id;
            if (string.IsNullOrEmpty(adminId))
                return Unauthorized(ApiResponseDto<NotificationSentResponseDto>.Fail("Admin authentication required"));

            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Message))
                return BadRequest(ApiResponseDto<NotificationSentResponseDto>.Fail("Title and message are required"));

            var result = await _notificationService.BroadcastToSpecificUsersAsync(dto);
            return Ok(ApiResponseDto<NotificationSentResponseDto>.Ok(result, result.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting notification to specific users");
            return StatusCode(500, ApiResponseDto<NotificationSentResponseDto>.Fail("Internal error"));
        }
    }

    // ===== NOTIFY ABOUT NEW EVENT =====
    [HttpPost("notify-new-event/{eventId}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> NotifyNewEvent(
        int eventId,
        [FromQuery] string eventTitle,
        [FromQuery] string? category = null)
    {
        try
        {
            var adminId = _currentUser.Id;
            if (string.IsNullOrEmpty(adminId))
                return Unauthorized(ApiResponseDto<bool>.Fail("Admin authentication required"));

            if (string.IsNullOrWhiteSpace(eventTitle))
                return BadRequest(ApiResponseDto<bool>.Fail("Event title is required"));

            await _notificationService.NotifyUsersAboutNewEventAsync(eventId, eventTitle, category);
            return Ok(ApiResponseDto<bool>.Ok(true, "Notifications sent about new event"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error notifying users about new event {EventId}", eventId);
            return StatusCode(500, ApiResponseDto<bool>.Fail("Internal error"));
        }
    }

    // ===== NOTIFY ABOUT EVENT UPDATE =====
    [HttpPost("notify-event-update/{eventId}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> NotifyEventUpdate(
        int eventId,
        [FromQuery] string eventTitle,
        [FromQuery] string updateType = "modifié")
    {
        try
        {
            var adminId = _currentUser.Id;
            if (string.IsNullOrEmpty(adminId))
                return Unauthorized(ApiResponseDto<bool>.Fail("Admin authentication required"));

            if (string.IsNullOrWhiteSpace(eventTitle))
                return BadRequest(ApiResponseDto<bool>.Fail("Event title is required"));

            await _notificationService.NotifyUsersAboutEventUpdateAsync(eventId, eventTitle, updateType);
            return Ok(ApiResponseDto<bool>.Ok(true, "Notifications sent about event update"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error notifying users about event update {EventId}", eventId);
            return StatusCode(500, ApiResponseDto<bool>.Fail("Internal error"));
        }
    }
}
