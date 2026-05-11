namespace Eventhandler.Features.Admin.DTOs;

public class ValidateEventDto
{
    public string Status { get; set; } = string.Empty; // APPROVED or REJECTED
    public string? RejectionReason { get; set; }
}
