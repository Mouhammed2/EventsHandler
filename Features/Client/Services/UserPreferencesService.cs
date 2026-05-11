using Eventhandler.Data;
using Eventhandler.Features.Client.DTOs;
using Eventhandler.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Eventhandler.Features.Client.Services;

public class UserPreferencesService : IUserPreferencesService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UserPreferencesService> _logger;

    public UserPreferencesService(ApplicationDbContext context, ILogger<UserPreferencesService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<UserPreferencesDto> GetPreferencesAsync(string userId)
    {
        var preferences = await _context.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (preferences == null)
        {
            // Create default preferences if they don't exist
            preferences = await CreateDefaultPreferencesEntityAsync(userId);
        }

        return MapToDto(preferences);
    }

    public async Task<UserPreferencesDto> UpdatePreferencesAsync(string userId, UpdatePreferencesDto dto)
    {
        var preferences = await _context.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (preferences == null)
        {
            preferences = await CreateDefaultPreferencesEntityAsync(userId);
        }

        // Update notification preferences
        if (dto.EmailNotifications.HasValue)
            preferences.EmailNotifications = dto.EmailNotifications.Value;

        if (dto.PushNotifications.HasValue)
            preferences.PushNotifications = dto.PushNotifications.Value;

        if (dto.EventReminders.HasValue)
            preferences.EventReminders = dto.EventReminders.Value;

        if (dto.NewEventAlerts.HasValue)
            preferences.NewEventAlerts = dto.NewEventAlerts.Value;

        if (dto.FavoriteEventUpdates.HasValue)
            preferences.FavoriteEventUpdates = dto.FavoriteEventUpdates.Value;

        // Update content preferences
        if (dto.PreferredCategories != null)
            preferences.PreferredCategories = JsonSerializer.Serialize(dto.PreferredCategories);

        if (dto.PreferredCities != null)
            preferences.PreferredCities = JsonSerializer.Serialize(dto.PreferredCities);

        if (dto.MaxPriceRange.HasValue)
            preferences.MaxPriceRange = dto.MaxPriceRange.Value;

        if (dto.MinPriceRange.HasValue)
            preferences.MinPriceRange = dto.MinPriceRange.Value;

        // Update display preferences
        if (!string.IsNullOrEmpty(dto.Language))
            preferences.Language = dto.Language;

        if (!string.IsNullOrEmpty(dto.Theme))
            preferences.Theme = dto.Theme;

        // Update privacy settings
        if (dto.ProfileVisible.HasValue)
            preferences.ProfileVisible = dto.ProfileVisible.Value;

        if (dto.AllowComments.HasValue)
            preferences.AllowComments = dto.AllowComments.Value;

        preferences.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        _logger.LogInformation("Preferences updated for user {UserId}", userId);

        return MapToDto(preferences);
    }

    public async Task<UserPreferencesDto> CreateDefaultPreferencesAsync(string userId)
    {
        var preferences = await CreateDefaultPreferencesEntityAsync(userId);
        return MapToDto(preferences);
    }

    public async Task<bool> PreferencesExistAsync(string userId)
    {
        return await _context.UserPreferences.AnyAsync(p => p.UserId == userId);
    }

    private async Task<UserPreferences> CreateDefaultPreferencesEntityAsync(string userId)
    {
        var preferences = new UserPreferences
        {
            UserId = userId,
            EmailNotifications = true,
            PushNotifications = true,
            EventReminders = true,
            NewEventAlerts = true,
            FavoriteEventUpdates = true,
            Language = "fr",
            Theme = "light",
            ProfileVisible = true,
            AllowComments = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.UserPreferences.Add(preferences);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Default preferences created for user {UserId}", userId);
        return preferences;
    }

    private static UserPreferencesDto MapToDto(UserPreferences p)
    {
        return new UserPreferencesDto
        {
            Id = p.Id,
            UserId = p.UserId,
            EmailNotifications = p.EmailNotifications,
            PushNotifications = p.PushNotifications,
            EventReminders = p.EventReminders,
            NewEventAlerts = p.NewEventAlerts,
            FavoriteEventUpdates = p.FavoriteEventUpdates,
            PreferredCategories = string.IsNullOrEmpty(p.PreferredCategories)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(p.PreferredCategories) ?? new List<string>(),
            PreferredCities = string.IsNullOrEmpty(p.PreferredCities)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(p.PreferredCities) ?? new List<string>(),
            MaxPriceRange = p.MaxPriceRange,
            MinPriceRange = p.MinPriceRange,
            Language = p.Language,
            Theme = p.Theme,
            ProfileVisible = p.ProfileVisible,
            AllowComments = p.AllowComments,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };
    }
}
