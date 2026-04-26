using Microsoft.AspNetCore.Mvc;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;
using Eventhandler.Features.Client.Services;

namespace Eventhandler.Features.Client.Controllers;

[ApiController]
[Route("api/client/favorites")]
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

    [HttpPost("{eventId}/toggle")]
    public async Task<ActionResult<ApiResponseDto<FavoriteResponseDto>>> ToggleFavorite(int eventId, [FromQuery] int userId)
    {
        try
        {
            var result = await _favoriteService.ToggleFavoriteAsync(eventId, userId);
            return Ok(ApiResponseDto<FavoriteResponseDto>.Ok(result, result.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du toggle favorite");
            return StatusCode(500, ApiResponseDto<FavoriteResponseDto>.Fail("Erreur interne"));
        }
    }

    [HttpGet("{eventId}/status")]
    public async Task<ActionResult<ApiResponseDto<bool>>> IsFavorite(int eventId, [FromQuery] int userId)
    {
        try
        {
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
        int userId,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null)
    {
        try
        {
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