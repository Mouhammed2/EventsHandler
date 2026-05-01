using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;

namespace Eventhandler.Features.Client.Services;

public interface IFavoriteService
{

    Task<FavoriteResponseDto> ToggleFavoriteAsync(int eventId, string userId);  
    Task<bool> IsFavoriteAsync(int eventId, string userId);  
    Task<List<EventResponseDto>> GetUserFavoritesAsync(string userId, int? page = null, int? pageSize = null);  
    Task<int> GetFavoritesCountAsync(int eventId);
}
