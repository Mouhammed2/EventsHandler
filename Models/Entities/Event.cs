using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eventhandler.Models.Entities;

public class Event
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;          // ← Titre

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required]
    public DateTime EventDate { get; set; }                    // ← DateDebut

    public DateTime? EndDate { get; set; }                     // ← DateFin

    [Required]
    [MaxLength(500)]
    public string Location { get; set; } = string.Empty;       // ← Lieu

    public string? ExactAddress { get; set; }                  // ← AdresseExacte

    [Required]
    public int MaxParticipants { get; set; } = 50;             // ← NombrePlacesMax

    public int CurrentParticipants { get; set; } = 0;          // ← NombrePlacesReservees

    [Required]
    public int CompanyId { get; set; }                         // ← CreateurId (int)

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // ← DateCreation

    public DateTime? ValidatedAt { get; set; }                 // ← DateValidation

    public string? ValidatedBy { get; set; }                   // ← ValideurId

    public string? RejectionReason { get; set; }               // ← MotifRejet

    [Required]
    public string Status { get; set; } = "PENDING";            // ← Statut (en anglais)

    public bool IsVisible { get; set; } = false;               // ← EstVisible

    public int FavoritesCount { get; set; } = 0;               // ← NombreFavoris

    public string? Category { get; set; }                      // ← Categorie

    public string? ImageUrl { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; } = 0;                    // ← Ajout du prix

    public decimal? Latitude { get; set; }                     // ← Pour la carte
    public decimal? Longitude { get; set; }                    // ← Pour la carte

    // Propriétés calculées (non mappées à la DB)
    [NotMapped]
    public bool IsFull => CurrentParticipants >= MaxParticipants;

    [NotMapped]
    public int AvailableSpots => MaxParticipants - CurrentParticipants;

    // Propriétés de navigation
    [ForeignKey("CompanyId")]
    public virtual Company? Company { get; set; }

    public virtual ICollection<Comment>? Comments { get; set; }
    public virtual ICollection<Favorite>? Favorites { get; set; }
    public virtual ICollection<EventValidation>? Validations { get; set; }
}