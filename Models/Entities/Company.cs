using System.ComponentModel.DataAnnotations;

namespace Eventhandler.Models.Entities;

public class Company
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(255)]
    [EmailAddress]
    public string? Email { get; set; }

    [MaxLength(50)]
    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Propriétés de navigation
    public virtual ICollection<Event>? Events { get; set; }
}