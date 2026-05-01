// Features/Company/DTOs/CompanyEventResponseDto.cs
namespace Eventhandler.Features.Company.DTOs;

public class CompanyEventResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;  // ← Ajouter = string.Empty
    public string? Description { get; set; }
    public string? Category { get; set; }
    public DateTime EventDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Location { get; set; }
    public string? ExactAddress { get; set; }
    public decimal? Price { get; set; }
    public int MaxParticipants { get; set; }
    public int CurrentParticipants { get; set; }
    public string? ImageUrl { get; set; }
    public string Status { get; set; } = "PENDING";
    public string? ValidationNote { get; set; }
    public DateTime? ValidatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsVisible { get; set; }
}