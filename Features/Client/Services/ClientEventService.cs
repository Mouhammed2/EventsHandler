using Eventhandler.Data;
using Eventhandler.Helpers.Constants;
using Eventhandler.Models.DTOs.Comment;
using Eventhandler.Models.DTOs.Event;
using Eventhandler.Models.DTOs.Notification;
using Eventhandler.Models.DTOs.Shared;
using Eventhandler.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Eventhandler.Features.Client.Services;

public class ClientEventService : IClientEventService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ClientEventService> _logger;

    public ClientEventService(ApplicationDbContext context, ILogger<ClientEventService> logger)
    {
        _context = context;
        _logger = logger;
    }
    // ==================== 1. TOUS LES ÉVÉNEMENTS PUBLIÉS ====================
    public async Task<ApiResponseDto<List<EventResponseDto>>> GetAllPublishedEventsAsync(
        int page = 1,
        int pageSize = 10,
        string? categorie = null,
        string? recherche = null)
    {
        try
        {
            // 🔍 LOG AJOUTÉ POUR DEBUG
            _logger.LogInformation("🔍 Valeur de EventStatus.Published: '{Status}'", EventStatus.Published);

            var query = _context.Events
                .Include(e => e.Company)
                .Where(e => e.Status == EventStatus.Published)
                .AsQueryable();

            _logger.LogInformation("📊 Nombre d'événements après filtre status: {Count}", await query.CountAsync());

            if (!string.IsNullOrWhiteSpace(categorie))
                query = query.Where(e => e.Category == categorie);

            if (!string.IsNullOrWhiteSpace(recherche))
                query = query.Where(e =>
                    e.Title.Contains(recherche) ||
                    e.Description.Contains(recherche) ||
                    e.Location.Contains(recherche));

            var totalCount = await query.CountAsync();
            _logger.LogInformation("📊 Nombre total après tous filtres: {Count}", totalCount);

            var events = await query
                .OrderByDescending(e => e.EventDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EventResponseDto
                {
                    Id = e.Id,
                    Titre = e.Title,
                    Description = e.Description,
                    DateDebut = e.EventDate,
                    Lieu = e.Location,
                    AdresseExacte = e.ExactAddress ?? string.Empty,
                    Latitude = e.Latitude,
                    Longitude = e.Longitude,
                    PlacesDisponibles = e.MaxParticipants - e.CurrentParticipants,
                    NombrePlacesTotal = e.MaxParticipants,
                    Organisateur = e.Company != null ? e.Company.Name : "Inconnu",
                    OrganisateurId = e.CompanyId,
                    ImageUrl = e.ImageUrl ?? string.Empty,
                    EstComplet = e.CurrentParticipants >= e.MaxParticipants,
                    Categorie = e.Category ?? string.Empty,
                    Statut = e.Status,
                    Prix = e.Price,
                    DateCreation = e.CreatedAt,
                    NombreFavoris = e.FavoritesCount,
                    NombreCommentaires = e.Comments != null ? e.Comments.Count : 0
                })
                .ToListAsync();

            _logger.LogInformation("📊 Événements retournés: {Count}", events.Count);

            return ApiResponseDto<List<EventResponseDto>>.Ok(events,
                $"Page {page} sur {Math.Ceiling((double)totalCount / pageSize)}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des événements");
            return ApiResponseDto<List<EventResponseDto>>.Fail(
                "Une erreur est survenue lors de la récupération des événements");
        }
    }

    // ==================== 2. DÉTAIL D'UN ÉVÉNEMENT ====================
    public async Task<ApiResponseDto<EventDetailResponseDto>> GetPublishedEventByIdAsync(int id)
    {
        try
        {
            var eventItem = await _context.Events
                .Include(e => e.Company)
                .Include(e => e.Comments)
                .Where(e => e.Id == id && e.Status == EventStatus.Published)
                .Select(e => new EventDetailResponseDto
                {
                    Id = e.Id,
                    Titre = e.Title,
                    Description = e.Description ?? string.Empty,
                    DateDebut = e.EventDate,
                    DateFin = e.EndDate,
                    Lieu = e.Location,
                    AdresseExacte = e.ExactAddress,
                    Latitude = e.Latitude,
                    Longitude = e.Longitude,
                    NombrePlacesMax = e.MaxParticipants,
                    NombrePlacesReservees = e.CurrentParticipants,
                    PlacesRestantes = e.MaxParticipants - e.CurrentParticipants,
                    Prix = e.Price,
                    Organisateur = new OrganisateurDto
                    {
                        Id = e.CompanyId,
                        Nom = e.Company != null ? e.Company.Name : "Inconnu",
                        Email = e.Company != null ? e.Company.Email : null,
                        Telephone = e.Company != null ? e.Company.Phone : null
                    },
                    NombreFavoris = e.FavoritesCount,
                    NombreCommentaires = e.Comments != null ? e.Comments.Count : 0,
                    Categorie = e.Category,
                    ImageUrl = e.ImageUrl,
                    EstComplet = e.CurrentParticipants >= e.MaxParticipants,
                    Statut = e.Status,
                    Commentaires = e.Comments != null ? e.Comments.Select(c => new CommentDto
                    {
                        Id = c.Id,
                        Contenu = c.Content,
                        AuteurId = c.UserId,
                        AuteurNom = "",
                        AuteurType = c.UserType,
                        Note = c.Rating,
                        DateCreation = c.CreatedAt
                    }).ToList() : null,
                    DateCreation = e.CreatedAt,
                    DateValidation = e.ValidatedAt
                })
                .FirstOrDefaultAsync();

            if (eventItem == null)
            {
                return ApiResponseDto<EventDetailResponseDto>.Fail(
                    $"L'événement avec l'ID {id} n'existe pas ou n'est pas disponible");
            }

            return ApiResponseDto<EventDetailResponseDto>.Ok(eventItem, "Événement récupéré avec succès");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération de l'événement {EventId}", id);
            return ApiResponseDto<EventDetailResponseDto>.Fail(
                "Une erreur est survenue lors de la récupération de l'événement");
        }
    }

    // ==================== 3. RECHERCHE D'ÉVÉNEMENTS ====================
    public async Task<ApiResponseDto<List<EventResponseDto>>> SearchEventsAsync(
        string? searchTerm,
        DateTime? dateDebut,
        DateTime? dateFin,
        string? lieu)
    {
        try
        {
            var query = _context.Events
                .Include(e => e.Company)
                .Where(e => e.Status == EventStatus.Published)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(e =>
                    e.Title.Contains(searchTerm) ||
                    e.Description.Contains(searchTerm));
            }

            if (dateDebut.HasValue)
            {
                query = query.Where(e => e.EventDate >= dateDebut.Value);
            }

            if (dateFin.HasValue)
            {
                query = query.Where(e => e.EventDate <= dateFin.Value);
            }

            if (!string.IsNullOrWhiteSpace(lieu))
            {
                query = query.Where(e => e.Location.Contains(lieu));
            }

            var events = await query
                .OrderByDescending(e => e.EventDate)
                .Select(e => new EventResponseDto
                {
                    Id = e.Id,
                    Titre = e.Title,
                    Description = e.Description,
                    DateDebut = e.EventDate,
                    Lieu = e.Location,
                    PlacesDisponibles = e.MaxParticipants - e.CurrentParticipants,
                    Organisateur = e.Company != null ? e.Company.Name : "Inconnu",
                    ImageUrl = e.ImageUrl ?? string.Empty,
                    EstComplet = e.CurrentParticipants >= e.MaxParticipants,
                    Categorie = e.Category ?? string.Empty,
                    Prix = e.Price,
                    DateCreation = e.CreatedAt,
                    NombreFavoris = e.FavoritesCount,
                    NombreCommentaires = e.Comments != null ? e.Comments.Count : 0,
                    AdresseExacte = e.ExactAddress ?? string.Empty,
                    Latitude = e.Latitude,
                    Longitude = e.Longitude,
                    NombrePlacesTotal = e.MaxParticipants,
                    OrganisateurId = e.CompanyId,
                    Statut = e.Status
                })
                .ToListAsync();

            return ApiResponseDto<List<EventResponseDto>>.Ok(
                events,
                $"{events.Count} événement(s) trouvé(s)");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la recherche d'événements");
            return ApiResponseDto<List<EventResponseDto>>.Fail(
                "Une erreur est survenue lors de la recherche d'événements");
        }
    }

    // ==================== 4. ÉVÉNEMENTS À VENIR ====================
    public async Task<ApiResponseDto<List<EventResponseDto>>> GetUpcomingEventsAsync(int count = 5)
    {
        try
        {
            var events = await _context.Events
                .Include(e => e.Company)
                .Where(e => e.Status == EventStatus.Published && e.EventDate > DateTime.UtcNow)
                .OrderBy(e => e.EventDate)
                .Take(count)
                .Select(e => new EventResponseDto
                {
                    Id = e.Id,
                    Titre = e.Title,
                    Description = e.Description,
                    DateDebut = e.EventDate,
                    Lieu = e.Location,
                    PlacesDisponibles = e.MaxParticipants - e.CurrentParticipants,
                    Organisateur = e.Company != null ? e.Company.Name : "Inconnu",
                    ImageUrl = e.ImageUrl ?? string.Empty,
                    EstComplet = e.CurrentParticipants >= e.MaxParticipants,
                    Categorie = e.Category ?? string.Empty,
                    Prix = e.Price,
                    DateCreation = e.CreatedAt,
                    NombreFavoris = e.FavoritesCount,
                    NombreCommentaires = e.Comments != null ? e.Comments.Count : 0,
                    AdresseExacte = e.ExactAddress ?? string.Empty,
                    Latitude = e.Latitude,
                    Longitude = e.Longitude,
                    NombrePlacesTotal = e.MaxParticipants,
                    OrganisateurId = e.CompanyId,
                    Statut = e.Status
                })
                .ToListAsync();

            return ApiResponseDto<List<EventResponseDto>>.Ok(events, "Événements à venir récupérés avec succès");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des événements à venir");
            return ApiResponseDto<List<EventResponseDto>>.Fail(
                "Une erreur est survenue lors de la récupération des événements à venir");
        }
    }

    // ==================== 5. ÉVÉNEMENTS SUR CARTE ====================
    public async Task<ApiResponseDto<List<EventMapDto>>> GetEventsForMapAsync(
    double? latitude,
    double? longitude,
    double? radiusKm = 10)
    {
        try
        {
            var query = _context.Events
                .Where(e => e.Status == EventStatus.Published)
                .AsQueryable();

            // Filtre géographique (recherche dans un rayon)
            if (latitude.HasValue && longitude.HasValue && radiusKm.HasValue)
            {
                // Conversion approximative (1 degré ~ 111 km)
                var latDiff = radiusKm.Value / 111.0;
                var lonDiff = radiusKm.Value / (111.0 * Math.Cos(latitude.Value * Math.PI / 180.0));

                // Convertir les decimal? en double pour la comparaison
                query = query.Where(e =>
                    e.Latitude.HasValue && e.Longitude.HasValue &&
                    (double)e.Latitude.Value >= latitude.Value - latDiff &&
                    (double)e.Latitude.Value <= latitude.Value + latDiff &&
                    (double)e.Longitude.Value >= longitude.Value - lonDiff &&
                    (double)e.Longitude.Value <= longitude.Value + lonDiff);
            }

            var events = await query
                .Where(e => e.Latitude.HasValue && e.Longitude.HasValue)
                .Select(e => new EventMapDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    Latitude = (double)e.Latitude!,
                    Longitude = (double)e.Longitude!,
                    Location = e.Location,
                    EventDate = e.EventDate,
                    ImageUrl = e.ImageUrl ?? string.Empty
                })
                .ToListAsync();

            return ApiResponseDto<List<EventMapDto>>.Ok(events, $"{events.Count} événement(s) localisé(s)");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des événements pour la carte");
            return ApiResponseDto<List<EventMapDto>>.Fail(
                "Une erreur est survenue lors de la récupération des événements sur la carte");
        }
    }

    // ==================== 6. AJOUTER UN COMMENTAIRE ====================
    public async Task<ApiResponseDto<CommentDto>> AddCommentAsync(int eventId, CreateCommentDto commentDto)
    {
        try
        {
            var eventExists = await _context.Events.AnyAsync(e => e.Id == eventId);
            if (!eventExists)
            {
                return ApiResponseDto<CommentDto>.Fail($"L'événement avec l'ID {eventId} n'existe pas");
            }

            var comment = new Comment
            {
                EventId = eventId,
                UserId = commentDto.UserId,
                UserType = "CLIENT",
                Content = commentDto.Content,
                Rating = commentDto.Rating,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            var commentDtoResult = new CommentDto
            {
                Id = comment.Id,
                Contenu = comment.Content,
                AuteurId = comment.UserId,
                AuteurNom = "",
                AuteurType = comment.UserType,
                Note = comment.Rating,
                DateCreation = comment.CreatedAt
            };

            return ApiResponseDto<CommentDto>.Ok(commentDtoResult, "Commentaire ajouté avec succès");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'ajout du commentaire pour l'événement {EventId}", eventId);
            return ApiResponseDto<CommentDto>.Fail("Une erreur est survenue lors de l'ajout du commentaire");
        }
    }

    // ==================== 7. AJOUTER AUX FAVORIS ====================
    public async Task<ApiResponseDto<bool>> AddToFavoritesAsync(int eventId, string userId)
    {
        try
        {
            var eventExists = await _context.Events.AnyAsync(e => e.Id == eventId);
            if (!eventExists)
            {
                return ApiResponseDto<bool>.Fail($"L'événement avec l'ID {eventId} n'existe pas");
            }

            var existingFavorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.EventId == eventId && f.UserId == userId);

            if (existingFavorite != null)
            {
                return ApiResponseDto<bool>.Ok(false, "Cet événement est déjà dans vos favoris");
            }

            var favorite = new Favorite
            {
                EventId = eventId,
                UserId = userId,
                UserType = "CLIENT",
                CreatedAt = DateTime.UtcNow
            };

            _context.Favorites.Add(favorite);

            // Incrémenter le compteur de favoris
            var eventItem = await _context.Events.FindAsync(eventId);
            if (eventItem != null)
            {
                eventItem.FavoritesCount++;
            }

            await _context.SaveChangesAsync();

            return ApiResponseDto<bool>.Ok(true, "Événement ajouté aux favoris");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'ajout aux favoris");
            return ApiResponseDto<bool>.Fail("Une erreur est survenue lors de l'ajout aux favoris");
        }
    }

    // ==================== 8. RETIRER DES FAVORIS ====================
    public async Task<ApiResponseDto<bool>> RemoveFromFavoritesAsync(int eventId, string userId)
    {
        try
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.EventId == eventId && f.UserId == userId);

            if (favorite == null)
            {
                return ApiResponseDto<bool>.Ok(false, "Cet événement n'est pas dans vos favoris");
            }

            _context.Favorites.Remove(favorite);

            // Décrémenter le compteur de favoris
            var eventItem = await _context.Events.FindAsync(eventId);
            if (eventItem != null && eventItem.FavoritesCount > 0)
            {
                eventItem.FavoritesCount--;
            }

            await _context.SaveChangesAsync();

            return ApiResponseDto<bool>.Ok(true, "Événement retiré des favoris");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du retrait des favoris");
            return ApiResponseDto<bool>.Fail("Une erreur est survenue lors du retrait des favoris");
        }
    }

    // ==================== 9. FAVORIS D'UN UTILISATEUR ====================
    public async Task<ApiResponseDto<List<EventResponseDto>>> GetUserFavoritesAsync(string userId)
    {
        try
        {
            var favorites = await _context.Favorites
                .Where(f => f.UserId == userId)
                .Include(f => f.Event)
                .ThenInclude(e => e.Company)
                .Where(f => f.Event != null && f.Event.Status == EventStatus.Published)
                .Select(f => new EventResponseDto
                {
                    Id = f.Event!.Id,
                    Titre = f.Event.Title,
                    Description = f.Event.Description,
                    DateDebut = f.Event.EventDate,
                    Lieu = f.Event.Location,
                    AdresseExacte = f.Event.ExactAddress ?? string.Empty,
                    Latitude = f.Event.Latitude,
                    Longitude = f.Event.Longitude,
                    PlacesDisponibles = f.Event.MaxParticipants - f.Event.CurrentParticipants,
                    NombrePlacesTotal = f.Event.MaxParticipants,
                    Organisateur = f.Event.Company != null ? f.Event.Company.Name : "Inconnu",
                    OrganisateurId = f.Event.CompanyId,
                    ImageUrl = f.Event.ImageUrl ?? string.Empty,
                    EstComplet = f.Event.CurrentParticipants >= f.Event.MaxParticipants,
                    Categorie = f.Event.Category ?? string.Empty,
                    Statut = f.Event.Status,
                    Prix = f.Event.Price,
                    DateCreation = f.Event.CreatedAt,
                    NombreFavoris = f.Event.FavoritesCount,
                    NombreCommentaires = f.Event.Comments != null ? f.Event.Comments.Count : 0
                })
                .ToListAsync();

            _logger.LogInformation("{Count} favoris trouvés pour l'utilisateur {UserId}", favorites.Count, userId);

            return ApiResponseDto<List<EventResponseDto>>.Ok(
                favorites,
                favorites.Any() ? "Favoris récupérés avec succès" : "Aucun favori trouvé pour cet utilisateur"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des favoris pour l'utilisateur {UserId}", userId);
            return ApiResponseDto<List<EventResponseDto>>.Fail(
                "Une erreur est survenue lors de la récupération des favoris"
            );
        }
    }

    // ==================== 10. PARTAGER ÉVÉNEMENT ====================
    public async Task<ApiResponseDto<ShareLinkDto>> GenerateShareLinkAsync(int eventId)
    {
        try
        {
            var eventItem = await _context.Events.FindAsync(eventId);
            if (eventItem == null)
            {
                return ApiResponseDto<ShareLinkDto>.Fail($"L'événement avec l'ID {eventId} n'existe pas");
            }

            var shareUrl = $"https://eventhandler.com/events/{eventId}";
            var shareLink = new ShareLinkDto
            {
                ShareUrl = shareUrl,
                EventTitle = eventItem.Title,
                QrCodeBase64 = null // Optionnel: générer un QR code
            };

            return ApiResponseDto<ShareLinkDto>.Ok(shareLink, "Lien de partage généré avec succès");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la génération du lien de partage pour l'événement {EventId}", eventId);
            return ApiResponseDto<ShareLinkDto>.Fail("Une erreur est survenue lors de la génération du lien de partage");
        }
    }

    // ==================== 11. DISPONIBILITÉ ====================
    public async Task<ApiResponseDto<bool>> IsEventFullAsync(int eventId)
    {
        try
        {
            var eventItem = await _context.Events
                .Where(e => e.Id == eventId)
                .Select(e => new { e.MaxParticipants, e.CurrentParticipants })
                .FirstOrDefaultAsync();

            if (eventItem == null)
            {
                return ApiResponseDto<bool>.Fail($"Événement avec l'ID {eventId} non trouvé");
            }

            var isFull = eventItem.CurrentParticipants >= eventItem.MaxParticipants;
            return ApiResponseDto<bool>.Ok(isFull, isFull ? "Événement complet" : "Places disponibles");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la vérification de disponibilité pour l'événement {EventId}", eventId);
            return ApiResponseDto<bool>.Fail("Une erreur est survenue lors de la vérification de disponibilité");
        }
    }

    // ==================== 12. PLACES DISPONIBLES ====================
    public async Task<ApiResponseDto<int>> GetAvailableSeatsAsync(int eventId)
    {
        try
        {
            var eventItem = await _context.Events
                .Where(e => e.Id == eventId)
                .Select(e => new { e.MaxParticipants, e.CurrentParticipants })
                .FirstOrDefaultAsync();

            if (eventItem == null)
            {
                return ApiResponseDto<int>.Fail($"Événement avec l'ID {eventId} non trouvé");
            }

            var availableSeats = eventItem.MaxParticipants - eventItem.CurrentParticipants;
            return ApiResponseDto<int>.Ok(availableSeats, $"{availableSeats} place(s) disponible(s)");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du calcul des places disponibles pour l'événement {EventId}", eventId);
            return ApiResponseDto<int>.Fail("Une erreur est survenue lors du calcul des places disponibles");
        }
    }

    // ==================== 13. NOTIFICATIONS D'UN UTILISATEUR ====================
    public async Task<ApiResponseDto<List<NotificationDto>>> GetUserNotificationsAsync(string userId, bool onlyUnread = false)
    {
        try
        {
            var query = _context.Notifications
                .Where(n => n.UserId == userId)
                .AsQueryable();

            if (onlyUnread)
            {
                query = query.Where(n => !n.IsRead);
            }

            var notifications = await query
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Content = n.Content,
                    Type = n.Type,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt,
                    ReferenceId = n.ReferenceId,
                    ReferenceType = n.ReferenceType
                })
                .ToListAsync();

            return ApiResponseDto<List<NotificationDto>>.Ok(notifications, $"{notifications.Count} notification(s) trouvée(s)");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des notifications pour l'utilisateur {UserId}", userId);
            return ApiResponseDto<List<NotificationDto>>.Fail("Une erreur est survenue lors de la récupération des notifications");
        }
    }

    // ==================== 14. MARQUER NOTIFICATION COMME LUE ====================
    public async Task<ApiResponseDto<bool>> MarkNotificationAsReadAsync(int notificationId)
    {
        try
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification == null)
            {
                return ApiResponseDto<bool>.Fail($"La notification avec l'ID {notificationId} n'existe pas");
            }

            notification.IsRead = true;
            await _context.SaveChangesAsync();

            return ApiResponseDto<bool>.Ok(true, "Notification marquée comme lue");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du marquage de la notification {NotificationId}", notificationId);
            return ApiResponseDto<bool>.Fail("Une erreur est survenue lors du marquage de la notification");
        }
    }
    public async Task<ApiResponseDto<object>> CheckAvailabilityAsync(int eventId)
    {
        try
        {
            var isFullResult = await IsEventFullAsync(eventId);
            var availableSeatsResult = await GetAvailableSeatsAsync(eventId);

            var availabilityInfo = new
            {
                eventId = eventId,
                isFull = isFullResult.Data,
                availableSeats = availableSeatsResult.Data,
                hasAvailableSeats = availableSeatsResult.Data > 0
            };

            return ApiResponseDto<object>.Ok(availabilityInfo, "Disponibilité vérifiée");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la vérification de disponibilité pour l'événement {EventId}", eventId);
            return ApiResponseDto<object>.Fail("Une erreur est survenue lors de la vérification de disponibilité");
        }
    }
}