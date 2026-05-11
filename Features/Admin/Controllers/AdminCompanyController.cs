using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Features.Admin.Services;
using Eventhandler.Models.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Eventhandler.Features.Admin.Controllers;

[ApiController]
[Route("api/eventhandler/admin/companies")]
[Produces("application/json")]
public class AdminCompanyController : ControllerBase
{
    private readonly IAdminCompanyService _adminCompanyService;
    private readonly ILogger<AdminCompanyController> _logger;

    public AdminCompanyController(IAdminCompanyService adminCompanyService, ILogger<AdminCompanyController> logger)
    {
        _adminCompanyService = adminCompanyService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<AdminCompanyResponseDto>>>> GetAllCompanies(
        [FromQuery] bool? isActive = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        try
        {
            var result = await _adminCompanyService.GetAllCompaniesAsync(isActive, page, pageSize);
            return Ok(ApiResponseDto<PagedResultDto<AdminCompanyResponseDto>>.Ok(result, "Companies retrieved"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving companies");
            return StatusCode(500, ApiResponseDto<PagedResultDto<AdminCompanyResponseDto>>.Fail("Internal error"));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<AdminCompanyResponseDto>>> GetCompanyById(string id)
    {
        try
        {
            var result = await _adminCompanyService.GetCompanyByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponseDto<AdminCompanyResponseDto>.Fail("Company not found"));

            return Ok(ApiResponseDto<AdminCompanyResponseDto>.Ok(result, "Company retrieved"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving company");
            return StatusCode(500, ApiResponseDto<AdminCompanyResponseDto>.Fail("Internal error"));
        }
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<ApiResponseDto<AdminCompanyResponseDto>>> UpdateCompanyStatus(string id, [FromBody] CompanyStatusDto dto)
    {
        try
        {
            var result = await _adminCompanyService.UpdateCompanyStatusAsync(id, dto);
            return Ok(ApiResponseDto<AdminCompanyResponseDto>.Ok(result, $"Company {(dto.IsActive ? "activated" : "deactivated")} successfully"));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponseDto<AdminCompanyResponseDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating company status");
            return StatusCode(500, ApiResponseDto<AdminCompanyResponseDto>.Fail("Internal error"));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteCompany(string id)
    {
        try
        {
            var result = await _adminCompanyService.DeleteCompanyAsync(id);
            if (!result)
                return NotFound(ApiResponseDto<bool>.Fail("Company not found"));

            return Ok(ApiResponseDto<bool>.Ok(true, "Company deleted successfully"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponseDto<bool>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting company");
            return StatusCode(500, ApiResponseDto<bool>.Fail("Internal error"));
        }
    }
}
