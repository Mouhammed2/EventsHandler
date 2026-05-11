using Eventhandler.Data;
using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eventhandler.Features.Admin.Services;

public class AdminDashboardService : IAdminDashboardService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AdminDashboardService> _logger;

    public AdminDashboardService(ApplicationDbContext context, ILogger<AdminDashboardService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        var totalEvents = await _context.Events.CountAsync();
        var pendingEvents = await _context.Events.CountAsync(e => e.Status == "PENDING");
        var approvedEvents = await _context.Events.CountAsync(e => e.Status == "APPROVED");
        var rejectedEvents = await _context.Events.CountAsync(e => e.Status == "REJECTED");

        var totalCompanies = await _context.Companies.CountAsync();
        var activeCompanies = await _context.Companies.CountAsync(c => c.IsActive);
        var inactiveCompanies = totalCompanies - activeCompanies;

        var totalUsers = await _context.UserProfiles.CountAsync();
        var totalFavorites = await _context.Favorites.CountAsync();
        var totalComments = await _context.Comments.CountAsync();

        // Top companies by event count
        var topCompanies = await _context.Events
            .Where(e => !string.IsNullOrEmpty(e.CompanyId))
            .GroupBy(e => e.CompanyId)
            .Select(g => new { CompanyId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync();

        var companyIds = topCompanies.Select(t => t.CompanyId).ToList();
        var companyNames = await _context.Companies
            .Where(c => companyIds.Contains(c.Id))
            .Select(c => new { c.Id, c.Name })
            .ToDictionaryAsync(c => c.Id, c => c.Name);

        var topCompanyDtos = topCompanies.Select(t => new TopCompanyDto
        {
            Id = t.CompanyId,
            Name = companyNames.GetValueOrDefault(t.CompanyId, "Unknown"),
            EventCount = t.Count
        }).ToList();

        // Popular categories
        var popularCategories = await _context.Events
            .Where(e => !string.IsNullOrEmpty(e.Category) && e.Status == "APPROVED")
            .GroupBy(e => e.Category)
            .Select(g => new PopularCategoryDto
            {
                Category = g.Key!,
                EventCount = g.Count()
            })
            .OrderByDescending(c => c.EventCount)
            .Take(5)
            .ToListAsync();

        var currentYear = DateTime.UtcNow.Year;
        var monthlyStats = await GetMonthlyStatsForYearAsync(currentYear);

        return new DashboardStatsDto
        {
            TotalEvents = totalEvents,
            PendingEvents = pendingEvents,
            ApprovedEvents = approvedEvents,
            RejectedEvents = rejectedEvents,
            TotalCompanies = totalCompanies,
            ActiveCompanies = activeCompanies,
            InactiveCompanies = inactiveCompanies,
            TotalUsers = totalUsers,
            TotalFavorites = totalFavorites,
            TotalComments = totalComments,
            MonthlyStats = monthlyStats,
            TopCompanies = topCompanyDtos,
            PopularCategories = popularCategories
        };
    }

    public async Task<DashboardStatsDto> GetMonthlyStatsAsync(int year)
    {
        var monthlyStats = await GetMonthlyStatsForYearAsync(year);

        return new DashboardStatsDto
        {
            MonthlyStats = monthlyStats
        };
    }

    private async Task<List<MonthlyEventStatsDto>> GetMonthlyStatsForYearAsync(int year)
    {
        var startDate = new DateTime(year, 1, 1);
        var endDate = new DateTime(year, 12, 31);

        var events = await _context.Events
            .Where(e => e.CreatedAt >= startDate && e.CreatedAt <= endDate)
            .Select(e => new { e.CreatedAt, e.Status })
            .ToListAsync();

        var monthlyStats = new List<MonthlyEventStatsDto>();

        for (int month = 1; month <= 12; month++)
        {
            var monthEvents = events.Where(e => e.CreatedAt.Month == month).ToList();
            monthlyStats.Add(new MonthlyEventStatsDto
            {
                Month = new DateTime(year, month, 1).ToString("MMM"),
                Created = monthEvents.Count,
                Approved = monthEvents.Count(e => e.Status == "APPROVED")
            });
        }

        return monthlyStats;
    }
}
