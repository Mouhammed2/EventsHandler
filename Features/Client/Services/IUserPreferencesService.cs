using Eventhandler.Features.Client.DTOs;

namespace Eventhandler.Features.Client.Services;

public interface IUserPreferencesService
{
    Task<UserPreferencesDto> GetPreferencesAsync(string userId);
    Task<UserPreferencesDto> UpdatePreferencesAsync(string userId, UpdatePreferencesDto dto);
    Task<UserPreferencesDto> CreateDefaultPreferencesAsync(string userId);
    Task<bool> PreferencesExistAsync(string userId);
}
