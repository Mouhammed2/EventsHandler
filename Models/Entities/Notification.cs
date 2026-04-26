namespace Eventhandler.Models.Entities;

public class Notification
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;  // ← Changé: string au lieu de int
    public string UserType { get; set; } = "CLIENT";    // ← Ajouté
    public string Type { get; set; } = string.Empty;    // ← Ajouté
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty; // ← Changé: Content au lieu de Message
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; }
    public DateTime? SentAt { get; set; }               // ← Ajouté
    public int? ReferenceId { get; set; }               // ← Ajouté
    public string? ReferenceType { get; set; }          // ← Ajouté
}