namespace Eventhandler.Features.Company.DTOs
{
    public class EventValidationStatusDto
    {
        public int EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;  // PENDING, APPROVED, REJECTED
        public string? ValidationNote { get; set; }
        public DateTime? ValidatedAt { get; set; }
        public string? ValidatedBy { get; set; }
    }
}
