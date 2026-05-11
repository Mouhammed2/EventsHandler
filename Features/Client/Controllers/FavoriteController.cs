using Microsoft.AspNetCore.Mvc;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;
using Eventhandler.Features.Client.Services;

namespace Eventhandler.Features.Client.Controllers;

[ApiController]
[Route("api/eventhandler/client/favorites")]
[Produces("application/json")]
public class FavoriteController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;
    private readonly ILogger<FavoriteController> _logger;

    public FavoriteController(IFavoriteService favoriteService, ILogger<FavoriteController> logger)
    {
        _favoriteService = favoriteService;
        _logger = logger;
    }

    // ✅ Changé : eventId et userId en paramètres de query
    [HttpPost("toggle")]
    public async Task<ActionResult<ApiResponseDto<FavoriteResponseDto>>> ToggleFavorite(
        [FromQuery] int eventId,
        [FromQuery] string userId)
    {
        try
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest(ApiResponseDto<FavoriteResponseDto>.Fail("UserId est requis"));

            var result = await _favoriteService.ToggleFavoriteAsync(eventId, userId);
            return Ok(ApiResponseDto<FavoriteResponseDto>.Ok(result, result.Message));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponseDto<FavoriteResponseDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du toggle favorite");
            return StatusCode(500, ApiResponseDto<FavoriteResponseDto>.Fail("Erreur interne"));
        }
    }

    [HttpGet("status")]
    public async Task<ActionResult<ApiResponseDto<bool>>> IsFavorite(
        [FromQuery] int eventId,
        [FromQuery] string userId)
    {
        try
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest(ApiResponseDto<bool>.Fail("UserId est requis"));

            var result = await _favoriteService.IsFavoriteAsync(eventId, userId);
            return Ok(ApiResponseDto<bool>.Ok(result, result ? "Favori" : "Non favori"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la vérification favorite");
            return StatusCode(500, ApiResponseDto<bool>.Fail("Erreur interne"));
        }
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<ApiResponseDto<List<EventResponseDto>>>> GetUserFavorites(
        string userId,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null)
    {
        try
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest(ApiResponseDto<List<EventResponseDto>>.Fail("UserId est requis"));

            var result = await _favoriteService.GetUserFavoritesAsync(userId, page, pageSize);
            return Ok(ApiResponseDto<List<EventResponseDto>>.Ok(result, "Favoris récupérés"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des favoris");
            return StatusCode(500, ApiResponseDto<List<EventResponseDto>>.Fail("Erreur interne"));
        }
    }
}