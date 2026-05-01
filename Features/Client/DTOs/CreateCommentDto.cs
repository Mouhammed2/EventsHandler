namespace Eventhandler.Features.Client.DTOs;

public class CreateCommentDto
{
    public string Content { get; set; } = string.Empty;
    public int? Rating { get; set; } 
}
