using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eventhandler.Models.Entities;

public class Comment
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int EventId { get; set; }

    [Required]
    [MaxLength(255)]
    public string UserId { get; set; } = string.Empty;  // Au lieu de UtilisateurId

    [Required]
    public string UserType { get; set; } = "CLIENT";  // CLIENT ou COMPANY (important !)

    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;  // Au lieu de Contenu

    [Range(1, 5)]
    public int? Rating { get; set; }  // Au lieu de Note (1-5 étoiles)

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;  // Au lieu de DateCreation

    public bool IsDeleted { get; set; } = false;

    // Propriété de navigation
    [ForeignKey("EventId")]
    public virtual Event? Event { get; set; }

}