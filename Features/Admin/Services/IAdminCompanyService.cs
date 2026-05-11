using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Models.Shared;

namespace Eventhandler.Features.Admin.Services;

public interface IAdminCompanyService
{
    Task<PagedResultDto<AdminCompanyResponseDto>> GetAllCompaniesAsync(bool? isActive = null, int page = 1, int pageSize = 20);
    Task<AdminCompanyResponseDto?> GetCompanyByIdAsync(string companyId);
    Task<AdminCompanyResponseDto> UpdateCompanyStatusAsync(string companyId, CompanyStatusDto dto);
    Task<bool> DeleteCompanyAsync(string companyId);
}
