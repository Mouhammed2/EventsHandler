namespace Eventhandler.Features.Client.DTOs;

public class EventSearchDto
{
    public string? SearchTerm { get; set; }
    public string? Category { get; set; }
    public string? City { get; set; }
    public DateTime? StartDateFrom { get; set; }
    public DateTime? StartDateTo { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SortBy { get; set; } = "Date";
    public bool SortDescending { get; set; } = true;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
