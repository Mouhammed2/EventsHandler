using Eventhandler.Models.DTOs.Comment;
using Eventhandler.Models.DTOs.Event;
using Eventhandler.Models.DTOs.Notification;
using Eventhandler.Models.DTOs.Shared;

namespace Eventhandler.Features.Client.Services;

public interface IClientEventService
{
    // 1. Tous les événements publiés
    Task<ApiResponseDto<List<EventResponseDto>>> GetAllPublishedEventsAsync(
        int page = 1,
        int pageSize = 10,
        string? categorie = null,
        string? recherche = null);

    // 2. Détail d'un événement
    Task<ApiResponseDto<EventDetailResponseDto>> GetPublishedEventByIdAsync(int id);

    // 3. Recherche d'événements
    Task<ApiResponseDto<List<EventResponseDto>>> SearchEventsAsync(
        string? searchTerm,
        DateTime? dateDebut,
        DateTime? dateFin,
        string? lieu);

    // 4. Événements à venir
    Task<ApiResponseDto<List<EventResponseDto>>> GetUpcomingEventsAsync(int count = 5);

    // 5. Événements sur carte
    Task<ApiResponseDto<List<EventMapDto>>> GetEventsForMapAsync(
        double? latitude,
        double? longitude,
        double? radiusKm = 10);

    // 6. Ajouter un commentaire
    Task<ApiResponseDto<CommentDto>> AddCommentAsync(int eventId, CreateCommentDto commentDto);

    // 7. Ajouter aux favoris
    Task<ApiResponseDto<bool>> AddToFavoritesAsync(int eventId, string userId);

    // 8. Retirer des favoris
    Task<ApiResponseDto<bool>> RemoveFromFavoritesAsync(int eventId, string userId);

    // 9. Favoris d'un utilisateur
    Task<ApiResponseDto<List<EventResponseDto>>> GetUserFavoritesAsync(string userId);

    // 10. Partager un événement
    Task<ApiResponseDto<ShareLinkDto>> GenerateShareLinkAsync(int eventId);

    // 11. Vérifier si l'événement est complet
    Task<ApiResponseDto<bool>> IsEventFullAsync(int eventId);

    // 12. Nombre de places disponibles
    Task<ApiResponseDto<int>> GetAvailableSeatsAsync(int eventId);

    // 13. Notifications d'un utilisateur
    Task<ApiResponseDto<List<NotificationDto>>> GetUserNotificationsAsync(string userId, bool onlyUnread = false);

    // 14. Marquer notification comme lue
    Task<ApiResponseDto<bool>> MarkNotificationAsReadAsync(int notificationId);

    Task<ApiResponseDto<object>> CheckAvailabilityAsync(int eventId);

}