using Microsoft.EntityFrameworkCore;
using Eventhandler.Data;
using Eventhandler.Models.Entities;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;

namespace Eventhandler.Features.Client.Services;

public class EventService : IEventService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<EventService> _logger;

    public EventService(ApplicationDbContext context, ILogger<EventService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResultDto<EventResponseDto>> GetEventsAsync(EventSearchDto searchDto, int? userId = null)
    {
        var query = _context.Events
            .Include(e => e.Company)
            .Where(e => e.Status == "APPROVED" && e.IsVisible && e.EventDate >= DateTime.UtcNow)
            .AsQueryable();

        // Application des filtres
        if (!string.IsNullOrWhiteSpace(searchDto.Category))
            query = query.Where(e => e.Category != null && e.Category == searchDto.Category);

        if (!string.IsNullOrWhiteSpace(searchDto.City))
            query = query.Where(e => e.Location != null && e.Location.Contains(searchDto.City));

        if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
        {
            query = query.Where(e =>
                (e.Title != null && e.Title.Contains(searchDto.SearchTerm)) ||
                (e.Description != null && e.Description.Contains(searchDto.SearchTerm)) ||
                (e.Location != null && e.Location.Contains(searchDto.SearchTerm))
            );
        }

        if (searchDto.StartDateFrom.HasValue)
            query = query.Where(e => e.EventDate >= searchDto.StartDateFrom.Value);

        if (searchDto.StartDateTo.HasValue)
            query = query.Where(e => e.EventDate <= searchDto.StartDateTo.Value);

        if (searchDto.MinPrice.HasValue)
            query = query.Where(e => e.Price >= searchDto.MinPrice);

        if (searchDto.MaxPrice.HasValue)
            query = query.Where(e => e.Price <= searchDto.MaxPrice);

        // Application du tri
        query = searchDto.SortBy?.ToLower() switch
        {
            "date" => searchDto.SortDescending
                ? query.OrderByDescending(e => e.EventDate)
                : query.OrderBy(e => e.EventDate),
            "price" => searchDto.SortDescending
                ? query.OrderByDescending(e => e.Price)
                : query.OrderBy(e => e.Price),
            "title" => searchDto.SortDescending
                ? query.OrderByDescending(e => e.Title)
                : query.OrderBy(e => e.Title),
            _ => query.OrderByDescending(e => e.EventDate)
        };

        var totalCount = await query.CountAsync();

        var events = await query
            .Skip((searchDto.Page - 1) * searchDto.PageSize)
            .Take(searchDto.PageSize)
            .ToListAsync();

        // Récupération des favoris si userId est fourni
        var favoriteIds = new HashSet<int>();
        if (userId.HasValue && userId.Value > 0)
        {
            favoriteIds = await _context.Favorites
                .Where(f => f.UserId == userId.Value.ToString())
                .Select(f => f.EventId)
                .ToHashSetAsync();
        }

        var dtos = events.Select(e => new EventResponseDto
        {
            Id = e.Id,
            Title = e.Title ?? string.Empty,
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
            CompanyName = e.Company?.Name ?? "Inconnu",
            CommentsCount = e.Comments?.Count ?? 0,
            FavoritesCount = e.FavoritesCount,
            IsFavorite = favoriteIds.Contains(e.Id)
        }).ToList();

        return new PagedResultDto<EventResponseDto>(dtos, totalCount, searchDto.Page, searchDto.PageSize);
    }

    public async Task<EventDetailDto?> GetEventDetailsAsync(int eventId, int? userId = null)
    {
        var eventEntity = await _context.Events
            .Include(e => e.Company)
            .Include(e => e.Comments)
            .Include(e => e.Favorites)
            .FirstOrDefaultAsync(e => e.Id == eventId && e.Status == "APPROVED" && e.IsVisible);

        if (eventEntity == null)
            return null;

        var isFavorite = false;
        if (userId.HasValue && userId.Value > 0)
        {
            isFavorite = await _context.Favorites
                .AnyAsync(f => f.EventId == eventId && f.UserId == userId.Value.ToString());
        }

        return new EventDetailDto
        {
            Id = eventEntity.Id,
            Title = eventEntity.Title ?? string.Empty,
            Description = eventEntity.Description ?? string.Empty,
            Category = eventEntity.Category ?? string.Empty,
            StartDate = eventEntity.EventDate,
            EndDate = eventEntity.EndDate ?? eventEntity.EventDate,
            Address = eventEntity.ExactAddress ?? eventEntity.Location ?? string.Empty,
            City = eventEntity.Location,
            Country = null,
            Latitude = eventEntity.Latitude.HasValue ? (double)eventEntity.Latitude.Value : null,
            Longitude = eventEntity.Longitude.HasValue ? (double)eventEntity.Longitude.Value : null,
            ImageUrl = eventEntity.ImageUrl,
            Price = eventEntity.Price,
            CompanyName = eventEntity.Company?.Name ?? "Inconnu",
            CommentsCount = eventEntity.Comments?.Count ?? 0,
            FavoritesCount = eventEntity.FavoritesCount,
            IsFavorite = isFavorite,
            MaxParticipants = eventEntity.MaxParticipants,
            CurrentParticipants = eventEntity.CurrentParticipants,
            Comments = eventEntity.Comments?
                .Where(c => !c.IsDeleted)
                .Select(c => new CommentDto
                {
                    Id = c.Id,
                    UserName = c.UserId,
                    Content = c.Content,
                    CreatedAt = c.CreatedAt
                }).ToList() ?? new List<CommentDto>()
        };
    }

    public Task<PagedResultDto<EventResponseDto>> SearchEventsAsync(EventSearchDto searchDto, int? userId = null)
    {
        return GetEventsAsync(searchDto, userId);
    }

    public async Task<List<EventMapDto>> GetEventsForMapAsync(string? city = null, string? category = null)
    {
        var query = _context.Events
            .Where(e => e.Status == "APPROVED" && e.IsVisible && e.Latitude.HasValue && e.Longitude.HasValue);

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(e => e.Location != null && e.Location.Contains(city));

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(e => e.Category != null && e.Category == category);

        var events = await query.ToListAsync();

        return events.Select(e => new EventMapDto
        {
            Id = e.Id,
            Title = e.Title ?? string.Empty,
            Latitude = (double)e.Latitude!,
            Longitude = (double)e.Longitude!,
            StartDate = e.EventDate,
            City = e.Location
        }).ToList();
    }

    public Task<ShareEventDto> GetShareLinkAsync(int eventId)
    {
        String shareLink = $"https://eventhandler.com/events/{eventId}";
        String qrCodeUrl = $"https://api.qrserver.com/v1/create-qr-code/?size=150x150&data={Uri.EscapeDataString(shareLink)}";

        return Task.FromResult(new ShareEventDto
        {
            EventId = eventId,
            ShareLink = shareLink,
            QrCodeUrl = qrCodeUrl
        });
    }
}