using Microsoft.AspNetCore.Mvc;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Company.DTOs;
using Eventhandler.Features.Company.Services;

namespace Eventhandler.Features.Company.Controllers;

[ApiController]
[Route("api/company/events")]
[Produces("application/json")]
public class CompanyEventController : ControllerBase  // ✅ Ajouter ControllerBase
{
    private readonly ICompanyEventService _companyEventService;
    private readonly ILogger<CompanyEventController> _logger;

    public CompanyEventController(ICompanyEventService companyEventService, ILogger<CompanyEventController> logger)
    {
        _companyEventService = companyEventService;
        _logger = logger;
    }

    // Même pattern que le Client : lire le companyId depuis le header X-User-Id
    private string GetCompanyIdFromHeader()
    {
        return Request.Headers["X-User-Id"].ToString();
    }

    // ===== UC1 : AJOUTER ÉVÉNEMENT =====
    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<CompanyEventResponseDto>>> CreateEvent(
        [FromBody] CreateEventDto dto)
    {
        try
        {
            var companyId = GetCompanyIdFromHeader();

            if (string.IsNullOrEmpty(companyId))
                return Unauthorized(ApiResponseDto<CompanyEventResponseDto>.Fail("Non authentifié"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponseDto<CompanyEventResponseDto>.Fail("Données invalides"));

            var result = await _companyEventService.CreateEventAsync(companyId, dto);

            return Ok(ApiResponseDto<CompanyEventResponseDto>.Ok(
                result,
                "Événement soumis avec succès. En attente de validation par l'administrateur."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponseDto<CompanyEventResponseDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la création de l'événement");
            return StatusCode(500, ApiResponseDto<CompanyEventResponseDto>.Fail("Erreur interne"));
        }
    }

    // ===== UC2 : VOIR MES ÉVÉNEMENTS + STATUT =====
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<List<CompanyEventResponseDto>>>> GetMyEvents()
    {
        try
        {
            var companyId = GetCompanyIdFromHeader();

            if (string.IsNullOrEmpty(companyId))
                return Unauthorized(ApiResponseDto<List<CompanyEventResponseDto>>.Fail("Non authentifié"));

            var result = await _companyEventService.GetMyEventsAsync(companyId);

            return Ok(ApiResponseDto<List<CompanyEventResponseDto>>.Ok(result, "Événements récupérés"));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponseDto<List<CompanyEventResponseDto>>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des événements");
            return StatusCode(500, ApiResponseDto<List<CompanyEventResponseDto>>.Fail("Erreur interne"));
        }
    }

    // ===== UC3 : MODIFIER UN ÉVÉNEMENT (OPTIONNEL) =====
    [HttpPut("{eventId}")]
    public async Task<ActionResult<ApiResponseDto<CompanyEventResponseDto>>> UpdateEvent(
        int eventId,
        [FromBody] UpdateEventDto dto)
    {
        try
        {
            var companyId = GetCompanyIdFromHeader();

            if (string.IsNullOrEmpty(companyId))
                return Unauthorized(ApiResponseDto<CompanyEventResponseDto>.Fail("Non authentifié"));

            var result = await _companyEventService.UpdateEventAsync(companyId, eventId, dto);
            return Ok(ApiResponseDto<CompanyEventResponseDto>.Ok(result, "Événement mis à jour"));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponseDto<CompanyEventResponseDto>.Fail(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponseDto<CompanyEventResponseDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour de l'événement");
            return StatusCode(500, ApiResponseDto<CompanyEventResponseDto>.Fail("Erreur interne"));
        }
    }
}