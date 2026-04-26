namespace Eventhandler.Models.Entities;

public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }  // ← Changé: Phone au lieu de PhoneNumber
    public string? LogoUrl { get; set; }
    public bool IsActive { get; set; } = true;  // ← Changé: IsActive au lieu de IsVerified
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public ICollection<Event> Events { get; set; } = new List<Event>();
}