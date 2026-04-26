using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eventhandler.Models.Entities;

public class Favorite
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int EventId { get; set; }

    [Required]
    [MaxLength(255)]
    public string UserId { get; set; } = string.Empty;  // Au lieu de UtilisateurId

    [Required]
    public string UserType { get; set; } = "CLIENT";  // CLIENT ou COMPANY

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;  // Au lieu de DateAjout

    // Propriétés de navigation
    [ForeignKey("EventId")]
    public virtual Event? Event { get; set; }
}