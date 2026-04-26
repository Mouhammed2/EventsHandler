using Microsoft.EntityFrameworkCore;
using Eventhandler.Data;
using Eventhandler.Models.Entities;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs.User;

namespace Eventhandler.Features.Client.Services;

public class UserProfileService : IUserProfileService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UserProfileService> _logger;

    public UserProfileService(ApplicationDbContext context, ILogger<UserProfileService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<bool> ProfileExistsAsync(string userId)
    {
        return await _context.UserProfiles.AnyAsync(u => u.UserId == userId);
    }

    public async Task<UserProfileDto?> GetProfileAsync(string userId)
    {
        try
        {
            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (profile == null) return null;

            return new UserProfileDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                FirstName = profile.FirstName ?? string.Empty,
                LastName = profile.LastName ?? string.Empty,
                PhoneNumber = profile.PhoneNumber,
                Address = profile.Address,
                City = profile.City,
                Country = profile.Country,
                BirthDate = profile.BirthDate,
                ProfileCompleted = profile.ProfileCompleted,
                CreatedAt = profile.CreatedAt,
                UpdatedAt = profile.UpdatedAt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur dans GetProfileAsync");
            throw;
        }
    }

    public async Task<UserProfileDto> CompleteProfileAsync(string userId, CompleteProfileDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        var existingProfile = await _context.UserProfiles
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (existingProfile?.ProfileCompleted == true)
            throw new InvalidOperationException("Le profil a déjà été complété");

        UserProfile profile;

        if (existingProfile != null)
        {
            existingProfile.FirstName = dto.FirstName;
            existingProfile.LastName = dto.LastName;
            existingProfile.PhoneNumber = dto.PhoneNumber;
            existingProfile.Address = dto.Address;
            existingProfile.City = dto.City;
            existingProfile.Country = dto.Country;
            existingProfile.BirthDate = dto.BirthDate;
            existingProfile.ProfileCompleted = true;
            existingProfile.UpdatedAt = DateTime.UtcNow;
            profile = existingProfile;
        }
        else
        {
            profile = new UserProfile
            {
                UserId = userId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                City = dto.City,
                Country = dto.Country,
                BirthDate = dto.BirthDate,
                ProfileCompleted = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.UserProfiles.Add(profile);
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation("Profil complété pour userId: {UserId}", userId);

        return MapToDto(profile);
    }

    public async Task<UserProfileDto> UpdateProfileAsync(string userId, UpdateProfileDto dto)
    {
        var profile = await _context.UserProfiles
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (profile == null)
            throw new KeyNotFoundException($"Profil non trouvé");

        if (!string.IsNullOrWhiteSpace(dto.FirstName))
            profile.FirstName = dto.FirstName;
        if (!string.IsNullOrWhiteSpace(dto.LastName))
            profile.LastName = dto.LastName;
        if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
            profile.PhoneNumber = dto.PhoneNumber;
        if (!string.IsNullOrWhiteSpace(dto.Address))
            profile.Address = dto.Address;
        if (!string.IsNullOrWhiteSpace(dto.City))
            profile.City = dto.City;
        if (!string.IsNullOrWhiteSpace(dto.Country))
            profile.Country = dto.Country;
        if (dto.BirthDate.HasValue)
            profile.BirthDate = dto.BirthDate;

        profile.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return MapToDto(profile);
    }

    private static UserProfileDto MapToDto(UserProfile profile)
    {
        return new UserProfileDto
        {
            Id = profile.Id,
            UserId = profile.UserId,
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            PhoneNumber = profile.PhoneNumber,
            Address = profile.Address,
            City = profile.City,
            Country = profile.Country,
            BirthDate = profile.BirthDate,
            ProfileCompleted = profile.ProfileCompleted,
            CreatedAt = profile.CreatedAt,
            UpdatedAt = profile.UpdatedAt
        };
    }
}