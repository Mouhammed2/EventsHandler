using Microsoft.EntityFrameworkCore;
using Eventhandler.Data;
using Eventhandler.Models.Entities;
using Eventhandler.Features.Company.DTOs;

namespace Eventhandler.Features.Company.Services;

public class CompanyProfileService : ICompanyProfileService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CompanyProfileService> _logger;

    public CompanyProfileService(ApplicationDbContext context, ILogger<CompanyProfileService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<bool> ProfileExistsAsync(string companyId)
    {
        try
        {
            // ✅ Plus de conversion int
            return await _context.Companies.AnyAsync(c => c.Id == companyId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la vérification du profil");
            return false;
        }
    }

    public async Task<CompanyProfileDto?> GetProfileAsync(string companyId)
    {
        try
        {
            // ✅ Plus de conversion int
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == companyId);

            if (company == null)
                return null;

            return new CompanyProfileDto
            {
                Id = company.Id,
                CompanyId = company.Id.ToString(),
                CompanyName = company.Name,
                Siret = company.Siret,
                VatNumber = company.VatNumber,
                Email = company.Email,
                Phone = company.Phone,
                Address = company.Address,
                City = company.City,
                PostalCode = company.PostalCode,
                Country = company.Country,
                Website = company.Website,
                LogoUrl = company.LogoUrl,
                Description = company.Description,
                ProfileCompleted = !string.IsNullOrWhiteSpace(company.Name) &&
                                  !string.IsNullOrWhiteSpace(company.Email) &&
                                  !string.IsNullOrWhiteSpace(company.Phone),
                CreatedAt = company.CreatedAt,
                UpdatedAt = company.UpdatedAt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération du profil");
            throw;
        }
    }

    public async Task<CompanyProfileDto> CompleteProfileAsync(string companyId, CompleteCompanyProfileDto dto)
    {
        try
        {
            // ✅ Plus de conversion int, companyId est déjà string
            var existingCompany = await _context.Companies.FirstOrDefaultAsync(c => c.Id == companyId);

            if (existingCompany != null)
                throw new InvalidOperationException($"Un profil existe déjà pour cette entreprise");

            var company = new Models.Entities.Company
            {
                Id = companyId, 
                Name = dto.CompanyName,
                Siret = dto.Siret,
                VatNumber = dto.VatNumber,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                City = dto.City,
                PostalCode = dto.PostalCode,
                Country = dto.Country,
                Website = dto.Website,
                LogoUrl = dto.LogoUrl,
                Description = dto.Description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            return new CompanyProfileDto
            {
                Id = company.Id,
                CompanyId = company.Id.ToString(),
                CompanyName = company.Name,
                Siret = company.Siret,
                VatNumber = company.VatNumber,
                Email = company.Email,
                Phone = company.Phone,
                Address = company.Address,
                City = company.City,
                PostalCode = company.PostalCode,
                Country = company.Country,
                Website = company.Website,
                LogoUrl = company.LogoUrl,
                Description = company.Description,
                ProfileCompleted = true,
                CreatedAt = company.CreatedAt,
                UpdatedAt = company.UpdatedAt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la création du profil");
            throw;
        }
    }

    public async Task<CompanyProfileDto> UpdateProfileAsync(string companyId, UpdateCompanyProfileDto dto)
    {
        try
        {
            // ✅ Plus de conversion int
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == companyId)
                ?? throw new KeyNotFoundException($"Entreprise {companyId} non trouvée");

            if (!string.IsNullOrWhiteSpace(dto.CompanyName))
                company.Name = dto.CompanyName;

            if (!string.IsNullOrWhiteSpace(dto.Siret))
                company.Siret = dto.Siret;

            if (!string.IsNullOrWhiteSpace(dto.VatNumber))
                company.VatNumber = dto.VatNumber;

            if (!string.IsNullOrWhiteSpace(dto.Email))
                company.Email = dto.Email;

            if (!string.IsNullOrWhiteSpace(dto.Phone))
                company.Phone = dto.Phone;

            if (!string.IsNullOrWhiteSpace(dto.Address))
                company.Address = dto.Address;

            if (!string.IsNullOrWhiteSpace(dto.City))
                company.City = dto.City;

            if (!string.IsNullOrWhiteSpace(dto.PostalCode))
                company.PostalCode = dto.PostalCode;

            if (!string.IsNullOrWhiteSpace(dto.Country))
                company.Country = dto.Country;

            if (!string.IsNullOrWhiteSpace(dto.Website))
                company.Website = dto.Website;

            if (!string.IsNullOrWhiteSpace(dto.LogoUrl))
                company.LogoUrl = dto.LogoUrl;

            if (!string.IsNullOrWhiteSpace(dto.Description))
                company.Description = dto.Description;

            company.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new CompanyProfileDto
            {
                Id = company.Id,
                CompanyId = company.Id.ToString(),
                CompanyName = company.Name,
                Siret = company.Siret,
                VatNumber = company.VatNumber,
                Email = company.Email,
                Phone = company.Phone,
                Address = company.Address,
                City = company.City,
                PostalCode = company.PostalCode,
                Country = company.Country,
                Website = company.Website,
                LogoUrl = company.LogoUrl,
                Description = company.Description,
                ProfileCompleted = true,
                CreatedAt = company.CreatedAt,
                UpdatedAt = company.UpdatedAt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour du profil");
            throw;
        }
    }
}