namespace Eventhandler.Features.Client.DTOs;

public class UserPreferencesDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;

    // Notification preferences
    public bool EmailNotifications { get; set; } = true;
    public bool PushNotifications { get; set; } = true;
    public bool EventReminders { get; set; } = true;
    public bool NewEventAlerts { get; set; } = true;
    public bool FavoriteEventUpdates { get; set; } = true;

    // Content preferences
    public List<string> PreferredCategories { get; set; } = new();
    public List<string> PreferredCities { get; set; } = new();
    public decimal? MaxPriceRange { get; set; }
    public decimal? MinPriceRange { get; set; }

    // Display preferences
    public string Language { get; set; } = "fr";
    public string? Theme { get; set; } = "light";

    // Privacy settings
    public bool ProfileVisible { get; set; } = true;
    public bool AllowComments { get; set; } = true;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UpdatePreferencesDto
{
    // Notification preferences
    public bool? EmailNotifications { get; set; }
    public bool? PushNotifications { get; set; }
    public bool? EventReminders { get; set; }
    public bool? NewEventAlerts { get; set; }
    public bool? FavoriteEventUpdates { get; set; }

    // Content preferences
    public List<string>? PreferredCategories { get; set; }
    public List<string>? PreferredCities { get; set; }
    public decimal? MaxPriceRange { get; set; }
    public decimal? MinPriceRange { get; set; }

    // Display preferences
    public string? Language { get; set; }
    public string? Theme { get; set; }

    // Privacy settings
    public bool? ProfileVisible { get; set; }
    public bool? AllowComments { get; set; }
}
