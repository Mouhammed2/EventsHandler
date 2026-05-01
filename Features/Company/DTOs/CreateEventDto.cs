using System.ComponentModel.DataAnnotations;

namespace Eventhandler.Features.Company.DTOs;

public class CreateEventDto
{
    [Required(ErrorMessage = "Le titre est requis")]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "La catégorie est requise")]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date de début est requise")]
    public DateTime EventDate { get; set; }

    public DateTime? EndDate { get; set; }

    [StringLength(300)]
    public string? Location { get; set; }

    [StringLength(300)]
    public string? ExactAddress { get; set; }

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public decimal? Price { get; set; }

    public int MaxParticipants { get; set; } = 100;

    [StringLength(500)]
    public string? ImageUrl { get; set; }
}