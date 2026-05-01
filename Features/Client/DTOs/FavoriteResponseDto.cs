namespace Eventhandler.Features.Client.DTOs;

public class FavoriteResponseDto
{
    public bool IsFavorite { get; set; }
    public int FavoritesCount { get; set; }
    public string Message { get; set; } = string.Empty;
}
