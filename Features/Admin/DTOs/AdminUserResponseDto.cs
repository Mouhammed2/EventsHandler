using Eventhandler.Models.Entities;

namespace Eventhandler.Features.Admin.DTOs;

public class AdminUserResponseDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? City { get; set; }
    public UserRole Role { get; set; }
    public bool ProfileCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public int FavoriteCount { get; set; }
    public int CommentCount { get; set; }
}
