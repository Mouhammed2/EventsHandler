namespace Eventhandler.Models.Entities;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }  // ← Changé: EventDate au lieu de StartDate
    public DateTime? EndDate { get; set; }   // ← Changé: nullable
    public string? Location { get; set; }    
    public string? ExactAddress { get; set; } // ← Ajouté
    public decimal? Latitude { get; set; }    // ← Changé: decimal au lieu de double
    public decimal? Longitude { get; set; }   // ← Changé: decimal au lieu de double
    public int MaxParticipants { get; set; }
    public int CurrentParticipants { get; set; }
    public decimal? Price { get; set; }       // ← Changé: decimal au lieu de decimal?
    public int CompanyId { get; set; }
    public string? Category { get; set; }     // ← Changé: nullable
    public string? ImageUrl { get; set; }
    public string Status { get; set; } = "PENDING";  
    public DateTime CreatedAt { get; set; }
    public DateTime? ValidatedAt { get; set; }       // ← Ajouté
    public string? ValidatedBy { get; set; }         // ← Ajouté
    public string? RejectionReason { get; set; }     // ← Ajouté
    public bool IsVisible { get; set; } = true;      // ← Ajouté
    public int FavoritesCount { get; set; } = 0;    

    // Navigation properties
    public Company Company { get; set; } = null!;
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<EventValidation> Validations { get; set; } = new List<EventValidation>();
}