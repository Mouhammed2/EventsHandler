namespace Eventhandler.Features.Client.DTOs;

public class EventMapDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime StartDate { get; set; }
    public string? City { get; set; }
}
