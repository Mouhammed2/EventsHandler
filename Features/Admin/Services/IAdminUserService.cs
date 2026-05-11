using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Models.Shared;

namespace Eventhandler.Features.Admin.Services;

public interface IAdminUserService
{
    Task<PagedResultDto<AdminUserResponseDto>> GetAllUsersAsync(string? role = null, int page = 1, int pageSize = 20);
    Task<AdminUserResponseDto?> GetUserByIdAsync(string userId);
    Task<AdminUserResponseDto> UpdateUserRoleAsync(string userId, UpdateUserRoleDto dto);
    Task<bool> DeleteUserAsync(string userId);
}
