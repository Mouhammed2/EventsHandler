// Models/Entities/UserProfile.cs
using System.ComponentModel.DataAnnotations;

namespace Eventhandler.Models.Entities;

public enum UserRole
{
    CLIENT = 0,
    COMPANY = 1,
    ADMIN = 2
}

public class UserProfile
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public DateTime? BirthDate { get; set; }

    // ✅ Enum, pas de valeur par défaut string
    public UserRole Role { get; set; } = UserRole.CLIENT;

    public bool ProfileCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}