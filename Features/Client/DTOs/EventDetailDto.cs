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
    public string UserName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
