using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Features.Admin.Services;
using Eventhandler.Middleware;
using Eventhandler.Models.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Eventhandler.Features.Admin.Controllers;

[ApiController]
[Route("api/eventhandler/admin/events")]
[Produces("application/json")]
public class AdminEventController : ControllerBase
{
    private readonly IAdminEventService _adminEventService;
    private readonly ILogger<AdminEventController> _logger;
    private readonly CurrentUser _currentUser;

    public AdminEventController(IAdminEventService adminEventService, ILogger<AdminEventController> logger, CurrentUser currentUser)
    {
        _adminEventService = adminEventService;
        _logger = logger;
        _currentUser = currentUser;
    }

    [HttpGet("pending")]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<PendingEventResponseDto>>>> GetPendingEvents(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        try
        {
            var result = await _adminEventService.GetPendingEventsAsync(page, pageSize);
            return Ok(ApiResponseDto<PagedResultDto<PendingEventResponseDto>>.Ok(result, "Pending events retrieved"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending events");
            return StatusCode(500, ApiResponseDto<PagedResultDto<PendingEventResponseDto>>.Fail("Internal error"));
        }
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<PendingEventResponseDto>>>> GetAllEvents(
        [FromQuery] string? status = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        try
        {
            var result = await _adminEventService.GetAllEventsAsync(status, page, pageSize);
            return Ok(ApiResponseDto<PagedResultDto<PendingEventResponseDto>>.Ok(result, "Events retrieved"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving events");
            return StatusCode(500, ApiResponseDto<PagedResultDto<PendingEventResponseDto>>.Fail("Internal error"));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<PendingEventResponseDto>>> GetEventById(int id)
    {
        try
        {
            var result = await _adminEventService.GetEventByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponseDto<PendingEventResponseDto>.Fail("Event not found"));

            return Ok(ApiResponseDto<PendingEventResponseDto>.Ok(result, "Event retrieved"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving event");
            return StatusCode(500, ApiResponseDto<PendingEventResponseDto>.Fail("Internal error"));
        }
    }

    [HttpPost("{id}/validate")]
    public async Task<ActionResult<ApiResponseDto<PendingEventResponseDto>>> ValidateEvent(int id, [FromBody] ValidateEventDto dto)
    {
        try
        {
            var adminId = _currentUser.Id;
            if (string.IsNullOrEmpty(adminId))
                return Unauthorized(ApiResponseDto<PendingEventResponseDto>.Fail("Admin authentication required"));

            var result = await _adminEventService.ValidateEventAsync(id, dto, adminId);
            return Ok(ApiResponseDto<PendingEventResponseDto>.Ok(result, $"Event {dto.Status.ToLower()} successfully"));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponseDto<PendingEventResponseDto>.Fail(ex.Message));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponseDto<PendingEventResponseDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating event");
            return StatusCode(500, ApiResponseDto<PendingEventResponseDto>.Fail("Internal error"));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteEvent(int id)
    {
        try
        {
            var result = await _adminEventService.DeleteEventAsync(id);
            if (!result)
                return NotFound(ApiResponseDto<bool>.Fail("Event not found"));

            return Ok(ApiResponseDto<bool>.Ok(true, "Event deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting event");
            return StatusCode(500, ApiResponseDto<bool>.Fail("Internal error"));
        }
    }
}
