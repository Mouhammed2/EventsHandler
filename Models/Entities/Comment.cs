namespace Eventhandler.Models.Entities;

public class Comment
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string UserId { get; set; } = string.Empty;  // ← Changé: string au lieu de int
    public string UserType { get; set; } = "CLIENT";    // ← Ajouté
    public string Content { get; set; } = string.Empty;
    public int? Rating { get; set; }                     // ← Ajouté
    public DateTime CreatedAt { get; set; }
    public bool IsDeleted { get; set; } = false;         // ← Ajouté

    // Navigation properties
    public Event Event { get; set; } = null!;
}