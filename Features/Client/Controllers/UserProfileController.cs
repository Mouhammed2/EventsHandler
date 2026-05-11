using Microsoft.AspNetCore.Mvc;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs.User;
using Eventhandler.Features.Client.Services;
using Eventhandler.Middleware.DTO;
using Eventhandler.Middleware;

namespace Eventhandler.Features.Client.Controllers;

[ApiController]
[Produces("application/json")]
public class UserProfileController : BaseController
{
    private readonly IUserProfileService _profileService;
    private readonly ILogger<UserProfileController> _logger;
    private readonly CurrentUser _currentUser;

    public UserProfileController(IUserProfileService profileService, ILogger<UserProfileController> logger, CurrentUser currentUser)
    {
        _profileService = profileService;
        _logger = logger;
        _currentUser = currentUser; 
    }

    // Récupérer l'userId directement du header (sans passer par le middleware)
    private string GetUserIdFromHeader()
    {
        return Request.Headers["X-User-Id"].ToString();
    }

    // Récupérer le rôle directement du header
    private string GetUserRoleFromHeader()
    {
        var role = Request.Headers["X-User-Role"].ToString();
        if (role.StartsWith("ROLE_"))
            role = role.Substring(5);
        return string.IsNullOrEmpty(role) ? "CLIENT" : role;
    }

    // ✅ Vérifier si profil existe
    [HttpGet("exists")]
    public async Task<ActionResult<ApiResponseDto<bool>>> ProfileExists()
    {
        try
        {
            string userId = _currentUser.Id;

            _logger.LogInformation($"ProfileExists - UserId: '{userId}'");

            if (string.IsNullOrEmpty(userId))
            {
                return Ok(ApiResponseDto<bool>.Ok(false, "Profil non trouvé - Header manquant"));
            }

            var exists = await _profileService.ProfileExistsAsync(userId);

            _logger.LogInformation($"ProfileExists - Existe: {exists}");

            return Ok(ApiResponseDto<bool>.Ok(exists, exists ? "Profil trouvé" : "Profil non trouvé"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur dans ProfileExists");
            return StatusCode(500, ApiResponseDto<bool>.Fail($"Erreur: {ex.Message}"));
        }
    }

    // ✅ Récupérer son propre profil
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<UserProfileDto>>> GetMyProfile()
    {
        try
        {
            var userId = GetUserIdFromHeader();

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(ApiResponseDto<UserProfileDto>.Fail("Non authentifié - Header manquant"));
            }

            var profile = await _profileService.GetProfileAsync(userId);

            if (profile == null)
                return Ok(ApiResponseDto<UserProfileDto>.Fail("Profil non trouvé"));

            return Ok(ApiResponseDto<UserProfileDto>.Ok(profile, "Profil récupéré"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur dans GetMyProfile");
            return StatusCode(500, ApiResponseDto<UserProfileDto>.Fail($"Erreur: {ex.Message}"));
        }
    }

    // ✅ Compléter son propre profil
    [HttpPost("complete")]
    public async Task<ActionResult<ApiResponseDto<UserProfileDto>>> CompleteMyProfile([FromBody] CompleteProfileDto dto)
    {
        try
        {
            var userId = GetUserIdFromHeader();

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(ApiResponseDto<UserProfileDto>.Fail("Non authentifié"));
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
            _logger.LogError(ex, "Erreur dans CompleteMyProfile");
            return StatusCode(500, ApiResponseDto<UserProfileDto>.Fail($"Erreur: {ex.Message}"));
        }
    }



    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok(new
        {
            message = "Pong",
            headers = Request.Headers.Keys,
            userId = Request.Headers["X-User-Id"].ToString()
        });
    }




    // ✅ Mettre à jour son propre profil
    [HttpPut]
    public async Task<ActionResult<ApiResponseDto<UserProfileDto>>> UpdateMyProfile([FromBody] UpdateProfileDto dto)
    {
        try
        {
            var userId = GetUserIdFromHeader();

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(ApiResponseDto<UserProfileDto>.Fail("Non authentifié"));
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
            _logger.LogError(ex, "Erreur dans UpdateMyProfile");
            return StatusCode(500, ApiResponseDto<UserProfileDto>.Fail($"Erreur: {ex.Message}"));
        }
    }
}