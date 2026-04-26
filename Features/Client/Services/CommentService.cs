using Microsoft.EntityFrameworkCore;
using Eventhandler.Data;
using Eventhandler.Models.Entities;
using Eventhandler.Models.Shared;
using Eventhandler.Features.Client.DTOs;

namespace Eventhandler.Features.Client.Services;

public class CommentService : ICommentService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CommentService> _logger;

    public CommentService(ApplicationDbContext context, ILogger<CommentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<CommentDto> AddCommentAsync(int eventId, int userId, CreateCommentDto dto)
    {
        var eventExists = await _context.Events.AnyAsync(e => e.Id == eventId);
        if (!eventExists)
            throw new KeyNotFoundException("Événement non trouvé");

        var comment = new Comment
        {
            EventId = eventId,
            UserId = userId.ToString(),  // ← Convertir en string
            UserType = "CLIENT",
            Content = dto.Content,
            Rating = null,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return new CommentDto
        {
            Id = comment.Id,
            UserName = $"Utilisateur {userId}",
            Content = comment.Content,
            CreatedAt = comment.CreatedAt
        };
    }

    public async Task<List<CommentDto>> GetEventCommentsAsync(int eventId, int? page = null, int? pageSize = null)
    {
        var query = _context.Comments
            .Where(c => c.EventId == eventId && !c.IsDeleted)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CommentDto
            {
                Id = c.Id,
                UserName = c.UserId,  // UserId est déjà string
                Content = c.Content,
                CreatedAt = c.CreatedAt
            });

        if (page.HasValue && pageSize.HasValue)
        {
            query = query.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<bool> DeleteCommentAsync(int commentId, int userId)
    {
        var comment = await _context.Comments
            .FirstOrDefaultAsync(c => c.Id == commentId && c.UserId == userId.ToString());  // ← Convertir

        if (comment == null)
            return false;

        comment.IsDeleted = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> GetCommentsCountAsync(int eventId)
    {
        return await _context.Comments
            .CountAsync(c => c.EventId == eventId && !c.IsDeleted);
    }
}