namespace Eventhandler.Features.Client.DTOs;

public class ShareEventDto
{
    public int EventId { get; set; }
    public string ShareLink { get; set; } = string.Empty;
    public string QrCodeUrl { get; set; } = string.Empty;
}
