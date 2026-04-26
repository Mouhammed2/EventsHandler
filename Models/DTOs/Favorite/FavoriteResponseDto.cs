namespace Eventhandler.Models.DTOs.Favorite;

public class FavoriteResponseDto
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public DateTime? EventDate { get; set; }
    public string EventLocation { get; set; } = string.Empty;
}
