using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;

namespace Eventhandler.Features.Client.Services;

public interface IEventService
{
    Task<PagedResultDto<EventResponseDto>> GetEventsAsync(EventSearchDto searchDto, int? userId = null);
    Task<EventDetailDto?> GetEventDetailsAsync(int eventId, int? userId = null);
    Task<PagedResultDto<EventResponseDto>> SearchEventsAsync(EventSearchDto searchDto, int? userId = null);
    Task<List<EventMapDto>> GetEventsForMapAsync(string? city = null, string? category = null);
    Task<ShareEventDto> GetShareLinkAsync(int eventId);
}
