using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;

namespace Eventhandler.Features.Client.Services;

public interface IFavoriteService
{
   
 Task<FavoriteResponseDto> ToggleFavoriteAsync(int eventId, int userId);
    Task<bool> IsFavoriteAsync(int eventId, int userId);
    Task<List<EventResponseDto>> GetUserFavoritesAsync(int userId, int? page = null, int? pageSize = null);
    Task<int> GetFavoritesCountAsync(int eventId);
}
