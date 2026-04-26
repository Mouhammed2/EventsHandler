// Models/Entities/UserProfile.cs
namespace Eventhandler.Models.Entities;

public class UserProfile
{
    public int Id { get; set; }  // ← Auto-incrémenté (int)
    public string UserId { get; set; } = string.Empty;  // ← GUID du Gateway (string)
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public DateTime? BirthDate { get; set; }
    public bool ProfileCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}