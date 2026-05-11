using Eventhandler.Features.Admin.DTOs;

namespace Eventhandler.Features.Admin.Services;

public interface IAdminDashboardService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync();
    Task<DashboardStatsDto> GetMonthlyStatsAsync(int year);
}
