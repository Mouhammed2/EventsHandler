using Microsoft.AspNetCore.Mvc;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;
using Eventhandler.Features.Client.Services;

namespace Eventhandler.Features.Client.Controllers;

[ApiController]
[Route("api/eventhandler/client/comments")]
[Produces("application/json")]
public class CommentController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly ILogger<CommentController> _logger;

    public CommentController(ICommentService commentService, ILogger<CommentController> logger)
    {
        _commentService = commentService;
        _logger = logger;
    }

    [HttpPost("event/{eventId}")]
    public async Task<ActionResult<ApiResponseDto<CommentDto>>> AddComment(
        int eventId,
        [FromQuery] string userId,  // ✅ Changé de int à string
        [FromBody] CreateCommentDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest(ApiResponseDto<CommentDto>.Fail("Le commentaire ne peut pas être vide"));

            if (string.IsNullOrWhiteSpace(userId))
                return BadRequest(ApiResponseDto<CommentDto>.Fail("UserId est requis"));

            var result = await _commentService.AddCommentAsync(eventId, userId, dto);
            return Ok(ApiResponseDto<CommentDto>.Ok(result, "Commentaire ajouté"));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponseDto<CommentDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'ajout du commentaire");
            return StatusCode(500, ApiResponseDto<CommentDto>.Fail("Erreur interne"));
        }
    }

    [HttpGet("event/{eventId}")]
    public async Task<ActionResult<ApiResponseDto<List<CommentDto>>>> GetEventComments(
        int eventId,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null)
    {
        try
        {
            var result = await _commentService.GetEventCommentsAsync(eventId, page, pageSize);
            return Ok(ApiResponseDto<List<CommentDto>>.Ok(result, "Commentaires récupérés"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des commentaires");
            return StatusCode(500, ApiResponseDto<List<CommentDto>>.Fail("Erreur interne"));
        }
    }

    [HttpDelete("{commentId}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteComment(int commentId, [FromQuery] string userId)  // ✅ Changé de int à string
    {
        try
        {
            if (string.IsNullOrWhiteSpace(userId))
                return BadRequest(ApiResponseDto<bool>.Fail("UserId est requis"));

            var result = await _commentService.DeleteCommentAsync(commentId, userId);
            if (!result)
                return NotFound(ApiResponseDto<bool>.Fail("Commentaire non trouvé"));

            return Ok(ApiResponseDto<bool>.Ok(result, "Commentaire supprimé"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la suppression du commentaire");
            return StatusCode(500, ApiResponseDto<bool>.Fail("Erreur interne"));
        }
    }
}