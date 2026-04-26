using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;

namespace Eventhandler.Features.Client.Services;

public interface ICommentService
{
    Task<CommentDto> AddCommentAsync(int eventId, int userId, CreateCommentDto dto);
    Task<List<CommentDto>> GetEventCommentsAsync(int eventId, int? page = null, int? pageSize = null);
    Task<bool> DeleteCommentAsync(int commentId, int userId);
    Task<int> GetCommentsCountAsync(int eventId);
}
