namespace Eventhandler.Features.Admin.DTOs;

public class DashboardStatsDto
{
    public int TotalEvents { get; set; }
    public int PendingEvents { get; set; }
    public int ApprovedEvents { get; set; }
    public int RejectedEvents { get; set; }
    public int TotalCompanies { get; set; }
    public int ActiveCompanies { get; set; }
    public int InactiveCompanies { get; set; }
    public int TotalUsers { get; set; }
    public int TotalFavorites { get; set; }
    public int TotalComments { get; set; }
    public List<MonthlyEventStatsDto> MonthlyStats { get; set; } = new();
    public List<TopCompanyDto> TopCompanies { get; set; } = new();
    public List<PopularCategoryDto> PopularCategories { get; set; } = new();
}

public class MonthlyEventStatsDto
{
    public string Month { get; set; } = string.Empty;
    public int Created { get; set; }
    public int Approved { get; set; }
}

public class TopCompanyDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int EventCount { get; set; }
}

public class PopularCategoryDto
{
    public string Category { get; set; } = string.Empty;
    public int EventCount { get; set; }
}
