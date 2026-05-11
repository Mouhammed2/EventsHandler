using Eventhandler.Data;
using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Models.Entities;
using Eventhandler.Models.Shared;
using Microsoft.EntityFrameworkCore;

namespace Eventhandler.Features.Admin.Services;

public class AdminCompanyService : IAdminCompanyService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AdminCompanyService> _logger;

    public AdminCompanyService(ApplicationDbContext context, ILogger<AdminCompanyService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResultDto<AdminCompanyResponseDto>> GetAllCompaniesAsync(bool? isActive = null, int page = 1, int pageSize = 20)
    {
        var query = _context.Companies.AsQueryable();

        if (isActive.HasValue)
            query = query.Where(c => c.IsActive == isActive.Value);

        query = query.OrderByDescending(c => c.CreatedAt);

        var totalCount = await query.CountAsync();
        var companies = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var companyIds = companies.Select(c => c.Id).ToList();
        var eventCounts = await _context.Events
            .Where(e => companyIds.Contains(e.CompanyId))
            .GroupBy(e => e.CompanyId)
            .Select(g => new { CompanyId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CompanyId, x => x.Count);

        var items = companies.Select(c => MapToAdminDto(c, eventCounts.GetValueOrDefault(c.Id, 0))).ToList();

        return new PagedResultDto<AdminCompanyResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AdminCompanyResponseDto?> GetCompanyByIdAsync(string companyId)
    {
        var company = await _context.Companies.FindAsync(companyId);
        if (company == null) return null;

        var eventCount = await _context.Events.CountAsync(e => e.CompanyId == companyId);
        return MapToAdminDto(company, eventCount);
    }

    public async Task<AdminCompanyResponseDto> UpdateCompanyStatusAsync(string companyId, CompanyStatusDto dto)
    {
        var company = await _context.Companies.FindAsync(companyId)
            ?? throw new KeyNotFoundException($"Company {companyId} not found");

        company.IsActive = dto.IsActive;
        company.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        _logger.LogInformation($"Company {companyId} status updated to {dto.IsActive}");

        var eventCount = await _context.Events.CountAsync(e => e.CompanyId == companyId);
        return MapToAdminDto(company, eventCount);
    }

    public async Task<bool> DeleteCompanyAsync(string companyId)
    {
        var company = await _context.Companies.FindAsync(companyId);
        if (company == null) return false;

        var hasEvents = await _context.Events.AnyAsync(e => e.CompanyId == companyId);
        if (hasEvents)
            throw new InvalidOperationException("Cannot delete company with existing events");

        _context.Companies.Remove(company);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Company {companyId} deleted by admin");
        return true;
    }

    private static AdminCompanyResponseDto MapToAdminDto(Models.Entities.Company c, int eventCount)
    {
        return new AdminCompanyResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Siret = c.Siret,
            Email = c.Email,
            Phone = c.Phone,
            City = c.City,
            IsActive = c.IsActive,
            CreatedAt = c.CreatedAt,
            EventCount = eventCount,
            ProfileCompleted = !string.IsNullOrEmpty(c.Name) && !string.IsNullOrEmpty(c.Email)
        };
    }
}
