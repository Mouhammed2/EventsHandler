using System.ComponentModel.DataAnnotations;

namespace Eventhandler.Models.Entities;

public class UserPreferences
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string UserId { get; set; } = string.Empty;

    // Notification preferences
    public bool EmailNotifications { get; set; } = true;
    public bool PushNotifications { get; set; } = true;
    public bool EventReminders { get; set; } = true;
    public bool NewEventAlerts { get; set; } = true;
    public bool FavoriteEventUpdates { get; set; } = true;

    // Content preferences
    public string? PreferredCategories { get; set; } // JSON array of categories
    public string? PreferredCities { get; set; } // JSON array of cities
    public decimal? MaxPriceRange { get; set; }
    public decimal? MinPriceRange { get; set; }

    // Display preferences
    public string Language { get; set; } = "fr";
    public string? Theme { get; set; } = "light";

    // Privacy settings
    public bool ProfileVisible { get; set; } = true;
    public bool AllowComments { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
