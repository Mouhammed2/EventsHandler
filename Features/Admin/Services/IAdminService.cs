using Eventhandler.Models.DTOs.Event;

namespace Eventhandler.Features.Admin.Services;

public interface IAdminService
{
    // Gestion des événements
    Task<List<EventResponseDto>> GetAllEventsAsync();
    Task<List<EventResponseDto>> GetPendingEventsAsync();
    Task<EventResponseDto?> GetEventByIdAsync(int id);

    // Validation
    Task<EventResponseDto?> ValidateEventAsync(int eventId);
    Task<EventResponseDto?> RejectEventAsync(int eventId, string reason);

    // Modification
    Task<EventResponseDto?> UpdateEventAsync(int id, UpdateEventRequestDto dto);
    Task<bool> DeleteEventAsync(int id);

    // Statistiques (optionnel)
    Task<object> GetDashboardStatsAsync();
}