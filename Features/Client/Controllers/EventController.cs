using Microsoft.AspNetCore.Mvc;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;
using Eventhandler.Features.Client.Services;
using Eventhandler.Middleware;

namespace Eventhandler.Features.Client.Controllers;

[ApiController]
[Route("api/event")]
[Produces("application/json")]
public class EventController : ControllerBase
{
    private readonly IEventService _eventService;
    private readonly ILogger<EventController> _logger;
    private readonly UserContextService _userContextService;

    public EventController(IEventService eventService, ILogger<EventController> logger, UserContextService userContextService)
    {
        _eventService = eventService;
        _logger = logger;
        _userContextService = userContextService;
    }

    [HttpGet("me")]
    private UserContext GetUserIdFromHeader()
    {
        return _userContextService.GetCurrentUser();
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<EventResponseDto>>>> GetEvents(
        [FromQuery] EventSearchDto searchDto)
    {
        try
        {
            var userId = GetUserIdFromHeader();
            var result = await _eventService.GetEventsAsync(searchDto, userId);
            return Ok(ApiResponseDto<PagedResultDto<EventResponseDto>>.Ok(result, "Événements récupérés"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des événements");
            return StatusCode(500, ApiResponseDto<PagedResultDto<EventResponseDto>>.Fail("Erreur interne"));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<EventDetailDto>>> GetEventDetails(int id)
    {
        try
        {
            var userId = GetUserIdFromHeader();
            var result = await _eventService.GetEventDetailsAsync(id, userId);
            if (result == null)
                return NotFound(ApiResponseDto<EventDetailDto>.Fail("Événement non trouvé"));

            return Ok(ApiResponseDto<EventDetailDto>.Ok(result, "Détails récupérés"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des détails");
            return StatusCode(500, ApiResponseDto<EventDetailDto>.Fail("Erreur interne"));
        }
    }

    [HttpGet("map")]
    public async Task<ActionResult<ApiResponseDto<List<EventMapDto>>>> GetEventsForMap(
        [FromQuery] string? city = null,
        [FromQuery] string? category = null)
    {
        try
        {
            var result = await _eventService.GetEventsForMapAsync(city, category);
            return Ok(ApiResponseDto<List<EventMapDto>>.Ok(result, "Événements sur carte récupérés"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des événements sur carte");
            return StatusCode(500, ApiResponseDto<List<EventMapDto>>.Fail("Erreur interne"));
        }
    }

    [HttpGet("{id}/share")]
    public async Task<ActionResult<ApiResponseDto<ShareEventDto>>> ShareEvent(int id)
    {
        try
        {
            var result = await _eventService.GetShareLinkAsync(id);
            return Ok(ApiResponseDto<ShareEventDto>.Ok(result, "Lien de partage généré"));
        }
        catch (KeyNotFoundException)
        {
            return NotFound(ApiResponseDto<ShareEventDto>.Fail("Événement non trouvé"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du partage");
            return StatusCode(500, ApiResponseDto<ShareEventDto>.Fail("Erreur interne"));
        }
    }
}