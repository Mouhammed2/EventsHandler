using Microsoft.EntityFrameworkCore;
using Eventhandler.Data;
using Eventhandler.Models.Entities;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;

namespace Eventhandler.Features.Client.Services;

public class FavoriteService : IFavoriteService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<FavoriteService> _logger;

    public FavoriteService(ApplicationDbContext context, ILogger<FavoriteService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // ✅ Signature correcte : (int eventId, string userId)
    public async Task<FavoriteResponseDto> ToggleFavoriteAsync(int eventId, string userId)
    {
        try
        {
            var eventExists = await _context.Events.AnyAsync(e => e.Id == eventId);
            if (!eventExists)
                throw new KeyNotFoundException($"Événement {eventId} non trouvé");

            var existingFavorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.EventId == eventId && f.UserId == userId);

            if (existingFavorite != null)
            {
                _context.Favorites.Remove(existingFavorite);
                await _context.SaveChangesAsync();

                var favoritesCount = await _context.Favorites.CountAsync(f => f.EventId == eventId);

                return new FavoriteResponseDto
                {
                    IsFavorite = false,
                    FavoritesCount = favoritesCount,
                    Message = "Retiré des favoris"
                };
            }
            else
            {
                var favorite = new Favorite
                {
                    EventId = eventId,
                    UserId = userId,
                    UserType = "CLIENT",
                    CreatedAt = DateTime.UtcNow
                };
                _context.Favorites.Add(favorite);
                await _context.SaveChangesAsync();

                var favoritesCount = await _context.Favorites.CountAsync(f => f.EventId == eventId);

                return new FavoriteResponseDto
                {
                    IsFavorite = true,
                    FavoritesCount = favoritesCount,
                    Message = "Ajouté aux favoris"
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du toggle favorite");
            throw;
        }
    }

    // ✅ Signature correcte : (int eventId, string userId)
    public async Task<bool> IsFavoriteAsync(int eventId, string userId)
    {
        try
        {
            return await _context.Favorites
                .AnyAsync(f => f.EventId == eventId && f.UserId == userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la vérification favorite");
            throw;
        }
    }

    // ✅ Signature correcte : (string userId, int? page, int? pageSize)
    public async Task<List<EventResponseDto>> GetUserFavoritesAsync(string userId, int? page = null, int? pageSize = null)
    {
        try
        {
            var query = _context.Favorites
                .Include(f => f.Event)
                    .ThenInclude(e => e.Company)
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => f.Event);

            if (page.HasValue && pageSize.HasValue && page.Value > 0 && pageSize.Value > 0)
            {
                query = query.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);
            }

            var events = await query.ToListAsync();

            return events.Select(e => new EventResponseDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description ?? string.Empty,
                Category = e.Category ?? string.Empty,
                StartDate = e.EventDate,
                EndDate = e.EndDate ?? e.EventDate,
                Address = e.ExactAddress ?? e.Location ?? string.Empty,
                City = e.Location ?? string.Empty,
                Country = null,
                Latitude = e.Latitude.HasValue ? (double)e.Latitude.Value : (double?)null,
                Longitude = e.Longitude.HasValue ? (double)e.Longitude.Value : (double?)null,
                ImageUrl = e.ImageUrl,
                Price = e.Price,
                CompanyName = e.Company?.Name ?? "Unknown",
                CommentsCount = e.Comments?.Count ?? 0,
                FavoritesCount = e.FavoritesCount,
                IsFavorite = true
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des favoris");
            throw;
        }
    }

    public async Task<int> GetFavoritesCountAsync(int eventId)
    {
        try
        {
            return await _context.Favorites.CountAsync(f => f.EventId == eventId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du comptage des favoris");
            throw;
        }
    }
}