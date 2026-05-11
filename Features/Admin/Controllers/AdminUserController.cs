using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Features.Admin.Services;
using Eventhandler.Models.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Eventhandler.Features.Admin.Controllers;

[ApiController]
[Route("api/eventhandler/admin/users")]
[Produces("application/json")]
public class AdminUserController : ControllerBase
{
    private readonly IAdminUserService _adminUserService;
    private readonly ILogger<AdminUserController> _logger;

    public AdminUserController(IAdminUserService adminUserService, ILogger<AdminUserController> logger)
    {
        _adminUserService = adminUserService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<AdminUserResponseDto>>>> GetAllUsers(
        [FromQuery] string? role = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        try
        {
            var result = await _adminUserService.GetAllUsersAsync(role, page, pageSize);
            return Ok(ApiResponseDto<PagedResultDto<AdminUserResponseDto>>.Ok(result, "Users retrieved"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users");
            return StatusCode(500, ApiResponseDto<PagedResultDto<AdminUserResponseDto>>.Fail("Internal error"));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<AdminUserResponseDto>>> GetUserById(string id)
    {
        try
        {
            var result = await _adminUserService.GetUserByIdAsync(id);
            if (result == null)
                return NotFound(ApiResponseDto<AdminUserResponseDto>.Fail("User not found"));

            return Ok(ApiResponseDto<AdminUserResponseDto>.Ok(result, "User retrieved"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user");
            return StatusCode(500, ApiResponseDto<AdminUserResponseDto>.Fail("Internal error"));
        }
    }

    [HttpPut("{id}/role")]
    public async Task<ActionResult<ApiResponseDto<AdminUserResponseDto>>> UpdateUserRole(string id, [FromBody] UpdateUserRoleDto dto)
    {
        try
        {
            var result = await _adminUserService.UpdateUserRoleAsync(id, dto);
            return Ok(ApiResponseDto<AdminUserResponseDto>.Ok(result, "User role updated successfully"));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponseDto<AdminUserResponseDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user role");
            return StatusCode(500, ApiResponseDto<AdminUserResponseDto>.Fail("Internal error"));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteUser(string id)
    {
        try
        {
            var result = await _adminUserService.DeleteUserAsync(id);
            if (!result)
                return NotFound(ApiResponseDto<bool>.Fail("User not found"));

            return Ok(ApiResponseDto<bool>.Ok(true, "User deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user");
            return StatusCode(500, ApiResponseDto<bool>.Fail("Internal error"));
        }
    }
}
