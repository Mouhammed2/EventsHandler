namespace Eventhandler.Features.Client.DTOs;

public class EventResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Address { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? Country { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? ImageUrl { get; set; }
    public decimal? Price { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public int CommentsCount { get; set; }
    public int FavoritesCount { get; set; }
    public bool IsFavorite { get; set; }
}
