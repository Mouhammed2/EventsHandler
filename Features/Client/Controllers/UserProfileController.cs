using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Eventhandler.Data;
using Eventhandler.Models.DTOs.Shared;
using Eventhandler.Models.Entities;
using Eventhandler.Models.DTOs.User;

namespace Eventhandler.Features.Client.Controllers;

[ApiController]
[Route("api/user/profile")]
[Produces("application/json")]
public class UserProfileController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UserProfileController> _logger;

    public UserProfileController(
        ApplicationDbContext context,
        ILogger<UserProfileController> logger)
    {
        _context = context;
        _logger = logger;
    }




    [HttpPost("test-post")]
    public IActionResult TestPost([FromBody] object data)
    {
        return Ok(new
        {
            message = "POST fonctionne!",
            receivedData = data,
            timestamp = DateTime.UtcNow
        });
    }


    // ==================== VÉRIFICATION ET CRÉATION ====================

    /// <summary>
    /// Vérifie si le profil utilisateur existe
    /// </summary>
    [HttpGet("exists/{userId}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> ProfileExists(string userId)
    {
        try
        {
            var exists = await _context.UserProfiles.AnyAsync(u => u.UserId == userId);
            return Ok(ApiResponseDto<bool>.Ok(exists, exists ? "Profil trouvé" : "Profil non trouvé"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la vérification du profil pour {UserId}", userId);
            return StatusCode(500, ApiResponseDto<bool>.Fail("Une erreur est survenue"));
        }
    }

    /// <summary>
    /// Récupère le profil utilisateur complet
    /// </summary>
    [HttpGet("{userId}")]
    public async Task<ActionResult<ApiResponseDto<UserProfileDto>>> GetProfile(string userId)
    {
        try
        {
            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (profile == null)
            {
                return Ok(ApiResponseDto<UserProfileDto>.Fail("Profil non trouvé", null));
            }

            var dto = new UserProfileDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                PhoneNumber = profile.PhoneNumber,
                Address = profile.Address,
                City = profile.City,
                Country = profile.Country,
                BirthDate = profile.BirthDate,
                ProfileCompleted = profile.ProfileCompleted,
                CreatedAt = profile.CreatedAt,
                UpdatedAt = profile.UpdatedAt
            };

            return Ok(ApiResponseDto<UserProfileDto>.Ok(dto, "Profil récupéré avec succès"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération du profil pour {UserId}", userId);
            return StatusCode(500, ApiResponseDto<UserProfileDto>.Fail("Une erreur est survenue"));
        }
    }

    /// <summary>
    /// Crée ou complète le profil utilisateur (première connexion)
    /// </summary>
    [HttpPost("complete/{userId}")]
    public async Task<ActionResult<ApiResponseDto<UserProfileDto>>> CompleteProfile(
    string userId,
    [FromBody] CompleteProfileDto dto)
    {
        try
        {
            // LOG 1: Vérifier les données reçues
            _logger.LogInformation("=== DÉBUT CRÉATION PROFIL ===");
            _logger.LogInformation("UserId reçu: {UserId}", userId);
            _logger.LogInformation("DTO reçu: {@Dto}", dto);

            if (dto == null)
            {
                _logger.LogWarning("DTO est null");
                return BadRequest(ApiResponseDto<UserProfileDto>.Fail("Les données sont vides"));
            }

            // LOG 2: Vérifier la validation du modèle
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                _logger.LogWarning("Erreurs de validation: {@Errors}", errors);
                return BadRequest(ApiResponseDto<UserProfileDto>.Fail($"Données invalides: {string.Join(", ", errors)}"));
            }

            // LOG 3: Vérifier la connexion à la base
            _logger.LogInformation("Vérification de la connexion à la base...");
            var canConnect = await _context.Database.CanConnectAsync();
            _logger.LogInformation("Connexion à la base: {CanConnect}", canConnect);

            // LOG 4: Vérifier si le profil existe
            _logger.LogInformation("Recherche du profil existant pour {UserId}", userId);
            var existingProfile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (existingProfile != null)
            {
                _logger.LogInformation("Profil existant trouvé: {@Profile}", existingProfile);
                if (existingProfile.ProfileCompleted)
                {
                    _logger.LogWarning("Profil déjà complété");
                    return BadRequest(ApiResponseDto<UserProfileDto>.Fail("Le profil a déjà été complété"));
                }
            }

            // LOG 5: Création du profil
            _logger.LogInformation("Création du profil...");
            UserProfile profile;

            if (existingProfile != null)
            {
                existingProfile.FirstName = dto.FirstName;
                existingProfile.LastName = dto.LastName;
                existingProfile.PhoneNumber = dto.PhoneNumber;
                existingProfile.Address = dto.Address;
                existingProfile.City = dto.City;
                existingProfile.Country = dto.Country;
                existingProfile.BirthDate = dto.BirthDate;
                existingProfile.ProfileCompleted = true;
                existingProfile.UpdatedAt = DateTime.UtcNow;
                profile = existingProfile;
            }
            else
            {
                profile = new UserProfile
                {
                    UserId = userId,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    PhoneNumber = dto.PhoneNumber,
                    Address = dto.Address,
                    City = dto.City,
                    Country = dto.Country,
                    BirthDate = dto.BirthDate,
                    ProfileCompleted = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _logger.LogInformation("Nouveau profil créé: {@Profile}", profile);
                _context.UserProfiles.Add(profile);
            }

            // LOG 6: Sauvegarde
            _logger.LogInformation("Sauvegarde dans la base...");
            await _context.SaveChangesAsync();

            // LOG 7: Succès
            _logger.LogInformation("Profil créé avec succès pour {UserId}", userId);

            var resultDto = new UserProfileDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                PhoneNumber = profile.PhoneNumber,
                Address = profile.Address,
                City = profile.City,
                Country = profile.Country,
                BirthDate = profile.BirthDate,
                ProfileCompleted = profile.ProfileCompleted,
                CreatedAt = profile.CreatedAt,
                UpdatedAt = profile.UpdatedAt
            };

            return Ok(ApiResponseDto<UserProfileDto>.Ok(resultDto, "Profil complété avec succès"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ERREUR lors de la complétion du profil pour {UserId}", userId);
            _logger.LogError("Message d'erreur: {Message}", ex.Message);
            _logger.LogError("StackTrace: {StackTrace}", ex.StackTrace);

            if (ex.InnerException != null)
            {
                _logger.LogError("Inner Exception: {InnerEx}", ex.InnerException.Message);
            }

            return StatusCode(500, ApiResponseDto<UserProfileDto>.Fail($"Erreur: {ex.Message}"));
        }
    }

    /// <summary>
    /// Met à jour le profil utilisateur (après première connexion)
    /// </summary>
    [HttpPut("{userId}")]
    public async Task<ActionResult<ApiResponseDto<UserProfileDto>>> UpdateProfile(
        string userId,
        [FromBody] UpdateProfileDto dto)
    {
        try
        {
            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (profile == null)
            {
                return NotFound(ApiResponseDto<UserProfileDto>.Fail("Profil non trouvé", null));
            }

            
            if (!string.IsNullOrWhiteSpace(dto.FirstName))
                profile.FirstName = dto.FirstName;
            if (!string.IsNullOrWhiteSpace(dto.LastName))
                profile.LastName = dto.LastName;
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
                profile.PhoneNumber = dto.PhoneNumber;
            if (!string.IsNullOrWhiteSpace(dto.Address))
                profile.Address = dto.Address;
            if (!string.IsNullOrWhiteSpace(dto.City))
                profile.City = dto.City;
            if (!string.IsNullOrWhiteSpace(dto.Country))
                profile.Country = dto.Country;
            if (dto.BirthDate.HasValue)
                profile.BirthDate = dto.BirthDate;

            profile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var resultDto = new UserProfileDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                PhoneNumber = profile.PhoneNumber,
                Address = profile.Address,
                City = profile.City,
                Country = profile.Country,
                BirthDate = profile.BirthDate,
                ProfileCompleted = profile.ProfileCompleted,
                CreatedAt = profile.CreatedAt,
                UpdatedAt = profile.UpdatedAt
            };

            return Ok(ApiResponseDto<UserProfileDto>.Ok(resultDto, "Profil mis à jour avec succès"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour du profil pour {UserId}", userId);
            return StatusCode(500, ApiResponseDto<UserProfileDto>.Fail("Une erreur est survenue"));
        }
    }
}