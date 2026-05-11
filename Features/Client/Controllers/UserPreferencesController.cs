using Microsoft.AspNetCore.Mvc;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;
using Eventhandler.Features.Client.Services;

namespace Eventhandler.Features.Client.Controllers;

[ApiController]
[Route("api/eventhandler/client/preferences")]
[Produces("application/json")]
public class UserPreferencesController : ControllerBase
{
    private readonly IUserPreferencesService _preferencesService;
    private readonly ILogger<UserPreferencesController> _logger;

    public UserPreferencesController(IUserPreferencesService preferencesService, ILogger<UserPreferencesController> logger)
    {
        _preferencesService = preferencesService;
        _logger = logger;
    }

    private string GetUserIdFromHeader()
    {
        return Request.Headers["X-User-Id"].ToString();
    }

    // ===== GET PREFERENCES =====
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<UserPreferencesDto>>> GetMyPreferences()
    {
        try
        {
            var userId = GetUserIdFromHeader();

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponseDto<UserPreferencesDto>.Fail("Non authentifié"));

            var result = await _preferencesService.GetPreferencesAsync(userId);
            return Ok(ApiResponseDto<UserPreferencesDto>.Ok(result, "Préférences récupérées"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des préférences");
            return StatusCode(500, ApiResponseDto<UserPreferencesDto>.Fail("Erreur interne"));
        }
    }

    // ===== CHECK IF PREFERENCES EXIST =====
    [HttpGet("exists")]
    public async Task<ActionResult<ApiResponseDto<bool>>> PreferencesExist()
    {
        try
        {
            var userId = GetUserIdFromHeader();

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponseDto<bool>.Fail("Non authentifié"));

            var exists = await _preferencesService.PreferencesExistAsync(userId);
            return Ok(ApiResponseDto<bool>.Ok(exists, exists ? "Préférences trouvées" : "Préférences non trouvées"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la vérification des préférences");
            return StatusCode(500, ApiResponseDto<bool>.Fail("Erreur interne"));
        }
    }

    // ===== CREATE DEFAULT PREFERENCES =====
    [HttpPost("init")]
    public async Task<ActionResult<ApiResponseDto<UserPreferencesDto>>> InitializePreferences()
    {
        try
        {
            var userId = GetUserIdFromHeader();

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponseDto<UserPreferencesDto>.Fail("Non authentifié"));

            if (await _preferencesService.PreferencesExistAsync(userId))
                return BadRequest(ApiResponseDto<UserPreferencesDto>.Fail("Les préférences existent déjà"));

            var result = await _preferencesService.CreateDefaultPreferencesAsync(userId);
            return Ok(ApiResponseDto<UserPreferencesDto>.Ok(result, "Préférences initialisées avec succès"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'initialisation des préférences");
            return StatusCode(500, ApiResponseDto<UserPreferencesDto>.Fail("Erreur interne"));
        }
    }

    // ===== UPDATE PREFERENCES =====
    [HttpPut]
    public async Task<ActionResult<ApiResponseDto<UserPreferencesDto>>> UpdatePreferences([FromBody] UpdatePreferencesDto dto)
    {
        try
        {
            var userId = GetUserIdFromHeader();

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponseDto<UserPreferencesDto>.Fail("Non authentifié"));

            var result = await _preferencesService.UpdatePreferencesAsync(userId, dto);
            return Ok(ApiResponseDto<UserPreferencesDto>.Ok(result, "Préférences mises à jour"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour des préférences");
            return StatusCode(500, ApiResponseDto<UserPreferencesDto>.Fail("Erreur interne"));
        }
    }
}
