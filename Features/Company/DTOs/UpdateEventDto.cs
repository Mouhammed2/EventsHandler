// Features/Company/DTOs/UpdateEventDto.cs
using System.ComponentModel.DataAnnotations;

namespace Eventhandler.Features.Company.DTOs;

public class UpdateEventDto
{
    [StringLength(200, MinimumLength = 3)]
    public string? Title { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    [StringLength(100)]
    public string? Category { get; set; }

    public DateTime? EventDate { get; set; }

    public DateTime? EndDate { get; set; }

    [StringLength(300)]
    public string? Location { get; set; }

    [StringLength(300)]
    public string? ExactAddress { get; set; }

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public decimal? Price { get; set; }

    public int? MaxParticipants { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }
}