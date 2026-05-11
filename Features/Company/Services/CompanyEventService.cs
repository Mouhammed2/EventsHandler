using Eventhandler.Data;
using Eventhandler.Features.Company.DTOs;
using Eventhandler.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eventhandler.Features.Company.Services;

public class CompanyEventService : ICompanyEventService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CompanyEventService> _logger;

    public CompanyEventService(ApplicationDbContext context, ILogger<CompanyEventService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<CompanyEventResponseDto> CreateEventAsync(string companyId, CreateEventDto dto)
    {
        try
        {
            // ✅ companyId est déjà string, pas de conversion
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == companyId)
                ?? throw new KeyNotFoundException($"Entreprise {companyId} non trouvée");

            var newEvent = new Event
            {
                Title = dto.Title,
                Description = dto.Description ?? string.Empty,
                Category = dto.Category,
                EventDate = dto.EventDate,
                EndDate = dto.EndDate,
                Location = dto.Location,
                ExactAddress = dto.ExactAddress,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Price = dto.Price,
                MaxParticipants = dto.MaxParticipants,
                ImageUrl = dto.ImageUrl,
                CompanyId = company.Id,  // ✅ string
                Status = "PENDING",
                IsVisible = false,
                CreatedAt = DateTime.UtcNow,
                FavoritesCount = 0,
                CurrentParticipants = 0
            };

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            return MapToDto(newEvent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la création de l'événement");
            throw;
        }
    }

    public async Task<List<CompanyEventResponseDto>> GetMyEventsAsync(string companyId)
    {
        try
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == companyId)
                ?? throw new KeyNotFoundException($"Entreprise {companyId} non trouvée");

            var events = await _context.Events
                .Where(e => e.CompanyId == company.Id)  // ✅ string
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            return events.Select(e => MapToDto(e)).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des événements");
            throw;
        }
    }

    public async Task<CompanyEventResponseDto> UpdateEventAsync(string companyId, int eventId, UpdateEventDto dto)
    {
        try
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == companyId)
                ?? throw new KeyNotFoundException($"Entreprise {companyId} non trouvée");

            var existingEvent = await _context.Events
                .FirstOrDefaultAsync(e => e.Id == eventId && e.CompanyId == company.Id)  // ✅ string
                ?? throw new KeyNotFoundException($"Événement {eventId} non trouvé");

            if (existingEvent.Status != "PENDING")
                throw new InvalidOperationException($"Impossible de modifier un événement qui est {existingEvent.Status}");

            if (!string.IsNullOrWhiteSpace(dto.Title))
                existingEvent.Title = dto.Title;

            if (!string.IsNullOrWhiteSpace(dto.Description))
                existingEvent.Description = dto.Description;

            if (!string.IsNullOrWhiteSpace(dto.Category))
                existingEvent.Category = dto.Category;

            if (dto.EventDate.HasValue)
                existingEvent.EventDate = dto.EventDate.Value;

            if (dto.EndDate.HasValue)
                existingEvent.EndDate = dto.EndDate;

            if (!string.IsNullOrWhiteSpace(dto.Location))
                existingEvent.Location = dto.Location;

            if (!string.IsNullOrWhiteSpace(dto.ExactAddress))
                existingEvent.ExactAddress = dto.ExactAddress;

            if (dto.Latitude.HasValue)
                existingEvent.Latitude = dto.Latitude;

            if (dto.Longitude.HasValue)
                existingEvent.Longitude = dto.Longitude;

            if (dto.Price.HasValue)
                existingEvent.Price = dto.Price;

            if (dto.MaxParticipants.HasValue)
                existingEvent.MaxParticipants = dto.MaxParticipants.Value;

            if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
                existingEvent.ImageUrl = dto.ImageUrl;

            existingEvent.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(existingEvent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la modification de l'événement");
            throw;
        }
    }

    private static CompanyEventResponseDto MapToDto(Event e)
    {
        return new CompanyEventResponseDto
        {
            Id = e.Id,
            Title = e.Title ?? string.Empty,
            Description = e.Description,
            Category = e.Category,
            EventDate = e.EventDate,
            EndDate = e.EndDate,
            Location = e.Location,
            ExactAddress = e.ExactAddress,
            Price = e.Price,
            MaxParticipants = e.MaxParticipants,
            CurrentParticipants = e.CurrentParticipants,
            ImageUrl = e.ImageUrl,
            Status = e.Status ?? "PENDING",
            IsVisible = e.IsVisible,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt
        };
    }
}