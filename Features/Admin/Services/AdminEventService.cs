using Eventhandler.Data;
using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Models.Entities;
using Eventhandler.Models.Shared;
using Microsoft.EntityFrameworkCore;

namespace Eventhandler.Features.Admin.Services;

public class AdminEventService : IAdminEventService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AdminEventService> _logger;

    public AdminEventService(ApplicationDbContext context, ILogger<AdminEventService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResultDto<PendingEventResponseDto>> GetPendingEventsAsync(int page = 1, int pageSize = 20)
    {
        var query = _context.Events
            .Include(e => e.Company)
            .Where(e => e.Status == "PENDING")
            .OrderByDescending(e => e.CreatedAt);

        var totalCount = await query.CountAsync();
        var events = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = events.Select(MapToPendingDto).ToList();

        return new PagedResultDto<PendingEventResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PagedResultDto<PendingEventResponseDto>> GetAllEventsAsync(string? status = null, int page = 1, int pageSize = 20)
    {
        var query = _context.Events
            .Include(e => e.Company)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(e => e.Status == status);

        query = query.OrderByDescending(e => e.CreatedAt);

        var totalCount = await query.CountAsync();
        var events = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = events.Select(MapToPendingDto).ToList();

        return new PagedResultDto<PendingEventResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PendingEventResponseDto?> GetEventByIdAsync(int eventId)
    {
        var evt = await _context.Events
            .Include(e => e.Company)
            .FirstOrDefaultAsync(e => e.Id == eventId);

        return evt == null ? null : MapToPendingDto(evt);
    }

    public async Task<PendingEventResponseDto> ValidateEventAsync(int eventId, ValidateEventDto dto, string adminUserId)
    {
        var evt = await _context.Events
            .Include(e => e.Company)
            .FirstOrDefaultAsync(e => e.Id == eventId)
            ?? throw new KeyNotFoundException($"Event {eventId} not found");

        if (dto.Status != "APPROVED" && dto.Status != "REJECTED")
            throw new ArgumentException("Status must be APPROVED or REJECTED");

        evt.Status = dto.Status;
        evt.ValidatedAt = DateTime.UtcNow;
        evt.ValidatedBy = adminUserId;
        evt.RejectionReason = dto.Status == "REJECTED" ? dto.RejectionReason : null;
        evt.IsVisible = dto.Status == "APPROVED";

        // Create validation history entry
        var validationHistory = new EventValidation
        {
            EventId = eventId,
            Status = dto.Status,
            Comments = dto.Status == "REJECTED" ? dto.RejectionReason : "Event validated successfully",
            ValidatedBy = adminUserId,
            ValidationDate = DateTime.UtcNow
        };
        _context.EventValidations.Add(validationHistory);

        await _context.SaveChangesAsync();
        _logger.LogInformation($"Event {eventId} {dto.Status} by admin {adminUserId}");

        return MapToPendingDto(evt);
    }

    public async Task<bool> DeleteEventAsync(int eventId)
    {
        var evt = await _context.Events.FindAsync(eventId);
        if (evt == null) return false;

        _context.Events.Remove(evt);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Event {eventId} deleted by admin");
        return true;
    }

    private static PendingEventResponseDto MapToPendingDto(Event e)
    {
        return new PendingEventResponseDto
        {
            Id = e.Id,
            Title = e.Title,
            Description = e.Description,
            EventDate = e.EventDate,
            EndDate = e.EndDate,
            Location = e.Location,
            Category = e.Category,
            Price = e.Price,
            ImageUrl = e.ImageUrl,
            Status = e.Status,
            CreatedAt = e.CreatedAt,
            CompanyId = e.CompanyId,
            CompanyName = e.Company?.Name ?? string.Empty,
            FavoritesCount = e.FavoritesCount
        };
    }
}
