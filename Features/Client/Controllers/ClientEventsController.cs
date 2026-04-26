using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Eventhandler.Features.Client.Services;
using Eventhandler.Models.DTOs.Event;
using Eventhandler.Models.DTOs.Shared;
using Eventhandler.Models.DTOs.Comment;
using Eventhandler.Models.DTOs.Notification;
using Eventhandler.Data;
using Microsoft.EntityFrameworkCore;
using Eventhandler.Helpers.Constants;

namespace Eventhandler.Features.Client.Controllers;

[ApiController]
[Route("api/event")]
[Produces("application/json")]
public class ClientEventsController : ControllerBase
{
    private readonly IClientEventService _clientEventService;
    private readonly ILogger<ClientEventsController> _logger;
    private readonly ApplicationDbContext _context;

    public ClientEventsController(
        IClientEventService clientEventService,
        ILogger<ClientEventsController> logger,
        ApplicationDbContext context)
    {
        _clientEventService = clientEventService;
        _logger = logger;
        _context = context;
    }

    // ==================== ENDPOINTS AVEC NOMS FIXES (DOIVENT ÊTRE AVANT {id}) ====================

    [HttpGet("hello")]
    public ActionResult<ApiResponseDto<string>> HelloWorld()
    {
        try
        {
            return Ok(ApiResponseDto<string>.Ok("Hello World from Event Service!", "API is working"));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponseDto<string>.Fail("An error occurred"));
        }
    }

    [HttpGet("debug")]
    public async Task<ActionResult<object>> Debug()
    {
        try
        {
            var total = await _context.Events.CountAsync();
            var published = await _context.Events.CountAsync(e => e.Status == "Published");

            var allEvents = await _context.Events
                .Select(e => new { e.Id, e.Title, e.Status, e.EventDate })
                .ToListAsync();

            return Ok(new
            {
                totalEvents = total,
                publishedCount = published,
                allEvents = allEvents,
                constantValue = EventStatus.Published,
                utcNow = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("upcoming")]
    public async Task<ActionResult<ApiResponseDto<List<EventResponseDto>>>> GetUpcomingEvents(
        [FromQuery] int count = 10)
    {
        try
        {
            _logger.LogInformation("Récupération des {Count} prochains événements", count);
            var result = await _clientEventService.GetUpcomingEventsAsync(count);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des événements à venir");
            return StatusCode(500, ApiResponseDto<List<EventResponseDto>>.Fail(
                "Une erreur est survenue lors de la récupération des événements à venir"));
        }
    }

    [HttpGet("search")]
    public async Task<ActionResult<ApiResponseDto<List<EventResponseDto>>>> SearchEvents(
        [FromQuery] string? searchTerm,
        [FromQuery] DateTime? dateDebut,
        [FromQuery] DateTime? dateFin,
        [FromQuery] string? lieu)
    {
        try
        {
            _logger.LogInformation("Recherche d'événements avec les critères: {SearchTerm}, {Lieu}", searchTerm, lieu);
            var result = await _clientEventService.SearchEventsAsync(searchTerm, dateDebut, dateFin, lieu);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la recherche d'événements");
            return StatusCode(500, ApiResponseDto<List<EventResponseDto>>.Fail(
                "Une erreur est survenue lors de la recherche d'événements"));
        }
    }

    [HttpGet("map")]
    public async Task<ActionResult<ApiResponseDto<List<EventMapDto>>>> GetEventsForMap(
        [FromQuery] double? latitude,
        [FromQuery] double? longitude,
        [FromQuery] double? radiusKm = 10)
    {
        try
        {
            _logger.LogInformation("Récupération des événements pour carte - Lat: {Lat}, Lng: {Lng}", latitude, longitude);
            var result = await _clientEventService.GetEventsForMapAsync(latitude, longitude, radiusKm);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des événements pour la carte");
            return StatusCode(500, ApiResponseDto<List<EventMapDto>>.Fail(
                "Une erreur est survenue lors de la récupération des événements sur la carte"));
        }
    }

    [HttpGet("favorites/{userId}")]
    public async Task<ActionResult<ApiResponseDto<List<EventResponseDto>>>> GetUserFavorites(string userId)
    {
        try
        {
            _logger.LogInformation("Récupération des favoris pour l'utilisateur {UserId}", userId);
            var result = await _clientEventService.GetUserFavoritesAsync(userId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des favoris pour l'utilisateur {UserId}", userId);
            return StatusCode(500, ApiResponseDto<List<EventResponseDto>>.Fail(
                "Une erreur est survenue lors de la récupération des favoris"));
        }
    }

    [HttpGet("notifications/{userId}")]
    public async Task<ActionResult<ApiResponseDto<List<NotificationDto>>>> GetUserNotifications(
        string userId,
        [FromQuery] bool onlyUnread = false)
    {
        try
        {
            _logger.LogInformation("Récupération des notifications pour l'utilisateur {UserId}", userId);
            var result = await _clientEventService.GetUserNotificationsAsync(userId, onlyUnread);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des notifications");
            return StatusCode(500, ApiResponseDto<List<NotificationDto>>.Fail(
                "Une erreur est survenue lors de la récupération des notifications"));
        }
    }

    [HttpPut("notifications/{notificationId}/read")]
    public async Task<ActionResult<ApiResponseDto<bool>>> MarkNotificationAsRead(int notificationId)
    {
        try
        {
            _logger.LogInformation("Marquage de la notification {NotificationId} comme lue", notificationId);
            var result = await _clientEventService.MarkNotificationAsReadAsync(notificationId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du marquage de la notification");
            return StatusCode(500, ApiResponseDto<bool>.Fail(
                "Une erreur est survenue lors du marquage de la notification"));
        }
    }

    [HttpPost("{id}/comments")]
    public async Task<ActionResult<ApiResponseDto<CommentDto>>> AddComment(
        int id,
        [FromBody] CreateCommentDto commentDto)
    {
        try
        {
            _logger.LogInformation("Ajout d'un commentaire pour l'événement {EventId}", id);
            var result = await _clientEventService.AddCommentAsync(id, commentDto);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'ajout du commentaire pour l'événement {EventId}", id);
            return StatusCode(500, ApiResponseDto<CommentDto>.Fail(
                "Une erreur est survenue lors de l'ajout du commentaire"));
        }
    }

    [HttpPost("{id}/favorites")]
    public async Task<ActionResult<ApiResponseDto<bool>>> AddToFavorites(
        int id,
        [FromQuery] string userId)
    {
        try
        {
            _logger.LogInformation("Ajout aux favoris - Événement {EventId}, Utilisateur {UserId}", id, userId);
            var result = await _clientEventService.AddToFavoritesAsync(id, userId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'ajout aux favoris");
            return StatusCode(500, ApiResponseDto<bool>.Fail(
                "Une erreur est survenue lors de l'ajout aux favoris"));
        }
    }

    [HttpDelete("{id}/favorites")]
    public async Task<ActionResult<ApiResponseDto<bool>>> RemoveFromFavorites(
        int id,
        [FromQuery] string userId)
    {
        try
        {
            _logger.LogInformation("Retrait des favoris - Événement {EventId}, Utilisateur {UserId}", id, userId);
            var result = await _clientEventService.RemoveFromFavoritesAsync(id, userId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du retrait des favoris");
            return StatusCode(500, ApiResponseDto<bool>.Fail(
                "Une erreur est survenue lors du retrait des favoris"));
        }
    }

    [HttpGet("{id}/share")]
    public async Task<ActionResult<ApiResponseDto<ShareLinkDto>>> GenerateShareLink(int id)
    {
        try
        {
            _logger.LogInformation("Génération du lien de partage pour l'événement {EventId}", id);
            var result = await _clientEventService.GenerateShareLinkAsync(id);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la génération du lien de partage");
            return StatusCode(500, ApiResponseDto<ShareLinkDto>.Fail(
                "Une erreur est survenue lors de la génération du lien de partage"));
        }
    }

    [HttpGet("{id}/availability")]
    public async Task<ActionResult<ApiResponseDto<object>>> CheckAvailability(int id)
    {
        try
        {
            _logger.LogInformation("Vérification de disponibilité pour l'événement {EventId}", id);
            var result = await _clientEventService.CheckAvailabilityAsync(id);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la vérification de disponibilité pour l'événement {EventId}", id);
            return StatusCode(500, ApiResponseDto<object>.Fail(
                "Une erreur est survenue lors de la vérification de disponibilité"));
        }
    }

    // ==================== ROUTE AVEC ID (DOIT ÊTRE EN DERNIER) ====================
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<EventDetailResponseDto>>> GetEventById(int id)
    {
        try
        {
            _logger.LogInformation("Récupération de l'événement {EventId}", id);
            var result = await _clientEventService.GetPublishedEventByIdAsync(id);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération de l'événement {EventId}", id);
            return StatusCode(500, ApiResponseDto<EventDetailResponseDto>.Fail(
                "Une erreur est survenue lors de la récupération de l'événement"));
        }
    }

    // ==================== ROUTE GENERIQUE POUR LISTE (DOIT ÊTRE EN DERNIER APRÈS LES ROUTES FIXES) ====================
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<List<EventResponseDto>>>> GetAllPublishedEvents(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? categorie = null,
        [FromQuery] string? recherche = null)
    {
        try
        {
            _logger.LogInformation("Récupération des événements - Page {Page}, Taille {PageSize}", page, pageSize);
            var result = await _clientEventService.GetAllPublishedEventsAsync(page, pageSize, categorie, recherche);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des événements");
            return StatusCode(500, ApiResponseDto<List<EventResponseDto>>.Fail(
                "Une erreur est survenue lors de la récupération des événements"));
        }
    }
}