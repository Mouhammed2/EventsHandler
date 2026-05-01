namespace Eventhandler.Features.Client.DTOs;

public class EventDetailDto : EventResponseDto
{
    public int MaxParticipants { get; set; }
    public int CurrentParticipants { get; set; }
    public List<CommentDto> Comments { get; set; } = new();
}

public class CommentDto
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int? Rating { get; set; }
    public DateTime CreatedAt { get; set; }
    public string UserName { get; set; } = string.Empty; // Optionnel: nom de l'utilisateur
    public string? UserAvatar { get; set; } // Optionnel

}
