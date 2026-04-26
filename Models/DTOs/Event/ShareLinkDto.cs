namespace Eventhandler.Models.DTOs.Event;

public class ShareLinkDto
{
    public string ShareUrl { get; set; } = string.Empty;
    public string EventTitle { get; set; } = string.Empty;
    public string? QrCodeBase64 { get; set; }
}
