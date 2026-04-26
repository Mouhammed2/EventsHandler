namespace Eventhandler.Models.Entities;

public class Favorite
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string UserId { get; set; } = string.Empty;  // ← Changé: string au lieu de int
    public string UserType { get; set; } = "CLIENT";    // ← Ajouté
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public Event Event { get; set; } = null!;
}