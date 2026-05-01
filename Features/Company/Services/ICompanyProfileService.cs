using Eventhandler.Features.Company.DTOs;

namespace Eventhandler.Features.Company.Services
{
    public interface ICompanyProfileService
    {
        Task<bool> ProfileExistsAsync(string companyId);
        Task<CompanyProfileDto?> GetProfileAsync(string companyId); 
        Task<CompanyProfileDto> CompleteProfileAsync(string companyId, CompleteCompanyProfileDto dto);
        Task<CompanyProfileDto> UpdateProfileAsync(string companyId, UpdateCompanyProfileDto dto);
    }
}
