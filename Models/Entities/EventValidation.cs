using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eventhandler.Models.Entities;

/// <summary>
/// Table d'historique des validations d'événements
/// </summary>
[Table("EventValidations")]
public class EventValidation
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int EventId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "PENDING"; // PENDING, APPROVED, REJECTED

    [MaxLength(1000)]
    public string? Comments { get; set; } // Raison du rejet ou commentaire

    [MaxLength(255)]
    public string? ValidatedBy { get; set; } // Admin qui a validé

    public DateTime ValidationDate { get; set; }

    // Navigation property
    [ForeignKey("EventId")]
    public virtual Event? Event { get; set; }
}