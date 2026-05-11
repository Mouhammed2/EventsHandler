using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Models.Shared;

namespace Eventhandler.Features.Admin.Services;

public interface IAdminEventService
{
    Task<PagedResultDto<PendingEventResponseDto>> GetPendingEventsAsync(int page = 1, int pageSize = 20);
    Task<PagedResultDto<PendingEventResponseDto>> GetAllEventsAsync(string? status = null, int page = 1, int pageSize = 20);
    Task<PendingEventResponseDto?> GetEventByIdAsync(int eventId);
    Task<PendingEventResponseDto> ValidateEventAsync(int eventId, ValidateEventDto dto, string adminUserId);
    Task<bool> DeleteEventAsync(int eventId);
}
