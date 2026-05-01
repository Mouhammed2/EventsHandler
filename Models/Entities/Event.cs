// Models/Entities/Event.cs
using Eventhandler.Models.Entities;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Location { get; set; }
    public string? ExactAddress { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int MaxParticipants { get; set; }
    public int CurrentParticipants { get; set; }
    public decimal? Price { get; set; }

    public string CompanyId { get; set; } = string.Empty;  // ← string

    public string? Category { get; set; }
    public string? ImageUrl { get; set; }
    public string Status { get; set; } = "PENDING";
    public DateTime CreatedAt { get; set; }
    public DateTime? ValidatedAt { get; set; }
    public string? ValidatedBy { get; set; }
    public string? RejectionReason { get; set; }
    public bool IsVisible { get; set; } = true;
    public int FavoritesCount { get; set; } = 0;
    public DateTime? UpdatedAt { get; set; }

    public Company Company { get; set; } = null!;
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public virtual ICollection<EventValidation> EventValidations { get; set; } = new List<EventValidation>();
}