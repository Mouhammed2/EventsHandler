using System.ComponentModel.DataAnnotations;

namespace Eventhandler.Models.Entities;

public class Notification
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string UserType { get; set; } = "CLIENT";  // CLIENT, COMPANY, ADMIN

    [Required]
    public string Type { get; set; } = "GENERAL";  // EVENT_VALIDATED, EVENT_REJECTED, NEW_COMMENT, EVENT_REMINDER

    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Content { get; set; } = string.Empty;

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? SentAt { get; set; }

    public int? ReferenceId { get; set; }  // ID de l'événement, commentaire, etc.
    public string? ReferenceType { get; set; }  // 'EVENT', 'COMMENT', etc.
}