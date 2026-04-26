namespace Eventhandler.Models.DTOs.Comment;

public class CreateCommentDto
{
    public string UserId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int? Rating { get; set; }
}
