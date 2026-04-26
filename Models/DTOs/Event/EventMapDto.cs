namespace Eventhandler.Models.DTOs.Event;

public class EventMapDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Location { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}
