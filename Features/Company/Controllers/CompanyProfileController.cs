using Microsoft.AspNetCore.Mvc;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Company.DTOs;
using Eventhandler.Features.Company.Services;

namespace Eventhandler.Features.Company.Controllers;

[ApiController]
[Produces("application/json")]
public class CompanyProfileController : BaseController
{
    private readonly ICompanyProfileService _profileService;
    private readonly ILogger<CompanyProfileController> _logger;

    public CompanyProfileController(ICompanyProfileService profileService, ILogger<CompanyProfileController> logger)
    {
        _profileService = profileService;
        _logger = logger;
    }

    private string GetCompanyIdFromHeader()
    {
        return Request.Headers["X-User-Id"].ToString();
    }

    [HttpGet("exists")]
    public async Task<ActionResult<ApiResponseDto<bool>>> ProfileExists()
    {
        try
        {
            var companyId = GetCompanyIdFromHeader();

            if (string.IsNullOrEmpty(companyId))
                return Ok(ApiResponseDto<bool>.Ok(false, "CompanyId manquant"));

            var exists = await _profileService.ProfileExistsAsync(companyId);
            return Ok(ApiResponseDto<bool>.Ok(exists, exists ? "Profil trouvé" : "Profil non trouvé"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur dans ProfileExists");
            return StatusCode(500, ApiResponseDto<bool>.Fail($"Erreur: {ex.Message}"));
        }
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<CompanyProfileDto>>> GetMyProfile()
    {
        try
        {
            var companyId = GetCompanyIdFromHeader();

            if (string.IsNullOrEmpty(companyId))
                return Unauthorized(ApiResponseDto<CompanyProfileDto>.Fail("Non authentifié"));

            var profile = await _profileService.GetProfileAsync(companyId);

            if (profile == null)
                return Ok(ApiResponseDto<CompanyProfileDto>.Fail("Profil non trouvé"));

            return Ok(ApiResponseDto<CompanyProfileDto>.Ok(profile, "Profil récupéré"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur dans GetMyProfile");
            return StatusCode(500, ApiResponseDto<CompanyProfileDto>.Fail($"Erreur: {ex.Message}"));
        }
    }

    [HttpPost("complete")]
    public async Task<ActionResult<ApiResponseDto<CompanyProfileDto>>> CompleteMyProfile([FromBody] CompleteCompanyProfileDto dto)
    {
        try
        {
            var companyId = GetCompanyIdFromHeader();

            if (string.IsNullOrEmpty(companyId))
                return Unauthorized(ApiResponseDto<CompanyProfileDto>.Fail("Non authentifié"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponseDto<CompanyProfileDto>.Fail("Données invalides"));

            var result = await _profileService.CompleteProfileAsync(companyId, dto);
            return Ok(ApiResponseDto<CompanyProfileDto>.Ok(result, "Profil complété"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponseDto<CompanyProfileDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur dans CompleteMyProfile");
            return StatusCode(500, ApiResponseDto<CompanyProfileDto>.Fail($"Erreur: {ex.Message}"));
        }
    }

    [HttpPut]
    public async Task<ActionResult<ApiResponseDto<CompanyProfileDto>>> UpdateMyProfile([FromBody] UpdateCompanyProfileDto dto)
    {
        try
        {
            var companyId = GetCompanyIdFromHeader();

            if (string.IsNullOrEmpty(companyId))
                return Unauthorized(ApiResponseDto<CompanyProfileDto>.Fail("Non authentifié"));

            var result = await _profileService.UpdateProfileAsync(companyId, dto);
            return Ok(ApiResponseDto<CompanyProfileDto>.Ok(result, "Profil mis à jour"));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponseDto<CompanyProfileDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur dans UpdateMyProfile");
            return StatusCode(500, ApiResponseDto<CompanyProfileDto>.Fail($"Erreur: {ex.Message}"));
        }
    }
}