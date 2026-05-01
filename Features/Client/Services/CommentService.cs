using Eventhandler.Data;
using Eventhandler.Features.Client.DTOs;
using Eventhandler.Models.Entities;
using Microsoft.EntityFrameworkCore;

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

    public async Task<CommentDto> AddCommentAsync(int eventId, string userId, CreateCommentDto dto)
    {
        try
        {
            // Vérifier si l'événement existe
            var eventExists = await _context.Events.AnyAsync(e => e.Id == eventId);
            if (!eventExists)
                throw new KeyNotFoundException($"Événement {eventId} non trouvé");

            var comment = new Comment
            {
                EventId = eventId,
                UserId = userId,
                Content = dto.Content,
                Rating = dto.Rating, // Maintenant Rating existe dans CreateCommentDto
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return new CommentDto
            {
                Id = comment.Id,
                EventId = comment.EventId,
                UserId = comment.UserId,
                Content = comment.Content,
                Rating = comment.Rating,
                CreatedAt = comment.CreatedAt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'ajout du commentaire");
            throw;
        }
    }

    public async Task<List<CommentDto>> GetEventCommentsAsync(int eventId, int? page = null, int? pageSize = null)
    {
        try
        {
            var query = _context.Comments
                .Where(c => c.EventId == eventId && !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAt);  // ← Correction: OrderByDescending retourne IOrderedQueryable

            if (page.HasValue && pageSize.HasValue && page.Value > 0 && pageSize.Value > 0)
            {
                query = (IOrderedQueryable<Comment>)query.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);
            }

            var comments = await query.ToListAsync();

            return comments.Select(c => new CommentDto
            {
                Id = c.Id,
                EventId = c.EventId,
                UserId = c.UserId,
                Content = c.Content,
                Rating = c.Rating,
                CreatedAt = c.CreatedAt
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des commentaires");
            throw;
        }
    }

    public async Task<bool> DeleteCommentAsync(int commentId, string userId)
    {
        try
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == commentId);
            if (comment == null)
                return false;

            // Vérifier que l'utilisateur est le propriétaire du commentaire
            if (comment.UserId != userId)
                throw new UnauthorizedAccessException("Vous n'êtes pas autorisé à supprimer ce commentaire");

            comment.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la suppression du commentaire");
            throw;
        }
    }

    public async Task<int> GetCommentsCountAsync(int eventId)
    {
        return await _context.Comments
            .CountAsync(c => c.EventId == eventId && !c.IsDeleted);
    }
}