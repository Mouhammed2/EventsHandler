using System.ComponentModel.DataAnnotations;
namespace Eventhandler.Models.DTOs.Event;


public class FavoriteResponseDto
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? EventTitle { get; set; }
    public DateTime? EventDate { get; set; }
    public string? EventLocation { get; set; }
}