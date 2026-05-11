namespace Eventhandler.Features.Admin.DTOs;

public class AdminCompanyResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Siret { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? City { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int EventCount { get; set; }
    public bool ProfileCompleted { get; set; }
}
