using Microsoft.AspNetCore.Mvc;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs.User;
using Eventhandler.Features.Client.Services;

namespace Eventhandler.Features.Client.Controllers;

[ApiController]
[Route("api/profile")]
[Produces("application/json")]
public class UserProfileController : ControllerBase
{
    private readonly IUserProfileService _profileService;
    private readonly ILogger<UserProfileController> _logger;

    public UserProfileController(IUserProfileService profileService, ILogger<UserProfileController> logger)
    {
        _profileService = profileService;
        _logger = logger;
    }

    // Récupérer l'userId depuis le header ajouté par l'API Gateway
    private string? GetUserIdFromHeader()
    {
        if (Request.Headers.TryGetValue("X-User-Id", out var userIdHeader))
        {
            return userIdHeader.ToString();
        }
        return null;
    }

    /// <summary>
    /// Vérifier si le profil existe (appelé après login)
    /// GET /api/profile/exists
    /// </summary>
    [HttpGet("exists")]
    public async Task<ActionResult<ApiResponseDto<bool>>> ProfileExists()
    {
        try
        {
            var userId = GetUserIdFromHeader();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(ApiResponseDto<bool>.Fail("Utilisateur non authentifié"));
            }

            var exists = await _profileService.ProfileExistsAsync(userId);
            return Ok(ApiResponseDto<bool>.Ok(exists, exists ? "Profil trouvé" : "Profil non trouvé"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la vérification");
            return StatusCode(500, ApiResponseDto<bool>.Fail("Erreur interne"));
        }
    }

    /// <summary>
    /// Récupérer le profil de l'utilisateur connecté
    /// GET /api/profile
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<UserProfileDto>>> GetProfile()
    {
        try
        {
            var userId = GetUserIdFromHeader();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(ApiResponseDto<UserProfileDto>.Fail("Utilisateur non authentifié"));
            }

            var profile = await _profileService.GetProfileAsync(userId);
            if (profile == null)
                return Ok(ApiResponseDto<UserProfileDto>.Fail("Profil non trouvé"));

            return Ok(ApiResponseDto<UserProfileDto>.Ok(profile, "Profil récupéré"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération");
            return StatusCode(500, ApiResponseDto<UserProfileDto>.Fail("Erreur interne"));
        }
    }

    /// <summary>
    /// Compléter le profil (première connexion)
    /// POST /api/profile/complete
    /// </summary>
    [HttpPost("complete")]
    public async Task<ActionResult<ApiResponseDto<UserProfileDto>>> CompleteProfile([FromBody] CompleteProfileDto dto)
    {
        try
        {
            var userId = GetUserIdFromHeader();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(ApiResponseDto<UserProfileDto>.Fail("Utilisateur non authentifié"));
            }

            if (!ModelState.IsValid)
                return BadRequest(ApiResponseDto<UserProfileDto>.Fail("Données invalides"));

            var result = await _profileService.CompleteProfileAsync(userId, dto);
            return Ok(ApiResponseDto<UserProfileDto>.Ok(result, "Profil complété"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponseDto<UserProfileDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la complétion");
            return StatusCode(500, ApiResponseDto<UserProfileDto>.Fail("Erreur interne"));
        }
    }

    /// <summary>
    /// Mettre à jour le profil
    /// PUT /api/profile
    /// </summary>
    [HttpPut]
    public async Task<ActionResult<ApiResponseDto<UserProfileDto>>> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        try
        {
            var userId = GetUserIdFromHeader();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(ApiResponseDto<UserProfileDto>.Fail("Utilisateur non authentifié"));
            }

            var result = await _profileService.UpdateProfileAsync(userId, dto);
            return Ok(ApiResponseDto<UserProfileDto>.Ok(result, "Profil mis à jour"));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponseDto<UserProfileDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour");
            return StatusCode(500, ApiResponseDto<UserProfileDto>.Fail("Erreur interne"));
        }
    }
}