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

    public async Task<FavoriteResponseDto> ToggleFavoriteAsync(int eventId, int userId)
    {
        var existingFavorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.EventId == eventId && f.UserId == userId.ToString());  // ← Convertir

        if (existingFavorite != null)
        {
            _context.Favorites.Remove(existingFavorite);
            await _context.SaveChangesAsync();
            return new FavoriteResponseDto { IsFavorite = false, Message = "Retiré des favoris" };
        }
        else
        {
            var favorite = new Favorite
            {
                EventId = eventId,
                UserId = userId.ToString(),  // ← Convertir
                UserType = "CLIENT",
                CreatedAt = DateTime.UtcNow
            };
            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();
            return new FavoriteResponseDto { IsFavorite = true, Message = "Ajouté aux favoris" };
        }
    }

    public async Task<bool> IsFavoriteAsync(int eventId, int userId)
    {
        return await _context.Favorites
            .AnyAsync(f => f.EventId == eventId && f.UserId == userId.ToString());  // ← Convertir
    }

    public async Task<List<EventResponseDto>> GetUserFavoritesAsync(int userId, int? page = null, int? pageSize = null)
    {
        var query = _context.Favorites
            .Include(f => f.Event)
                .ThenInclude(e => e.Company)
            .Where(f => f.UserId == userId.ToString())  // ← Convertir
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => f.Event);

        if (page.HasValue && pageSize.HasValue)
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
            City = e.Location,
            Country = null,
            Latitude = e.Latitude.HasValue ? (double)e.Latitude.Value : null,
            Longitude = e.Longitude.HasValue ? (double)e.Longitude.Value : null,
            ImageUrl = e.ImageUrl,
            Price = e.Price,
            CompanyName = e.Company?.Name ?? "Unknown",
            CommentsCount = e.Comments?.Count ?? 0,
            FavoritesCount = e.FavoritesCount,
            IsFavorite = true
        }).ToList();
    }

    public async Task<int> GetFavoritesCountAsync(int eventId)
    {
        return await _context.Favorites.CountAsync(f => f.EventId == eventId);
    }
}