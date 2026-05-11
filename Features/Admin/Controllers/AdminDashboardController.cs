using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Features.Admin.Services;
using Eventhandler.Models.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Eventhandler.Features.Admin.Controllers;

[ApiController]
[Route("api/eventhandler/admin/dashboard")]
[Produces("application/json")]
public class AdminDashboardController : ControllerBase
{
    private readonly IAdminDashboardService _dashboardService;
    private readonly ILogger<AdminDashboardController> _logger;

    public AdminDashboardController(IAdminDashboardService dashboardService, ILogger<AdminDashboardController> logger)
    {
        _dashboardService = dashboardService;
        _logger = logger;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<ApiResponseDto<DashboardStatsDto>>> GetDashboardStats()
    {
        try
        {
            var result = await _dashboardService.GetDashboardStatsAsync();
            return Ok(ApiResponseDto<DashboardStatsDto>.Ok(result, "Dashboard statistics retrieved"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving dashboard stats");
            return StatusCode(500, ApiResponseDto<DashboardStatsDto>.Fail("Internal error"));
        }
    }

    [HttpGet("monthly/{year}")]
    public async Task<ActionResult<ApiResponseDto<DashboardStatsDto>>> GetMonthlyStats(int year)
    {
        try
        {
            var result = await _dashboardService.GetMonthlyStatsAsync(year);
            return Ok(ApiResponseDto<DashboardStatsDto>.Ok(result, $"Monthly statistics for {year} retrieved"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving monthly stats");
            return StatusCode(500, ApiResponseDto<DashboardStatsDto>.Fail("Internal error"));
        }
    }
}
