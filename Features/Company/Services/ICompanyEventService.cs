using Eventhandler.Features.Company.DTOs;

namespace Eventhandler.Features.Company.Services
{
    public interface ICompanyEventService
    {
        Task<CompanyEventResponseDto> CreateEventAsync(string companyId, CreateEventDto dto);
        Task<List<CompanyEventResponseDto>> GetMyEventsAsync(string companyId);
        Task<CompanyEventResponseDto> UpdateEventAsync(string companyId, int eventId, UpdateEventDto dto);
    }
}
