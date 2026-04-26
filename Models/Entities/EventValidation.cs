using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eventhandler.Models.Entities;

public class EventValidation
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int EventId { get; set; }

    [MaxLength(255)]
    public string? ValidatedBy { get; set; }  // Email ou ID de l'admin

    public DateTime ValidationDate { get; set; } = DateTime.UtcNow;

    [MaxLength(1000)]
    public string? Comments { get; set; }

    [Required]
    public string Status { get; set; } = "PENDING";  // PENDING, APPROVED, REJECTED

    // Propriété de navigation
    [ForeignKey("EventId")]
    public virtual Event? Event { get; set; }
}