using Eventhandler.Data;
using Eventhandler.Features.Admin.DTOs;
using Eventhandler.Models.Entities;
using Eventhandler.Models.Shared;
using Microsoft.EntityFrameworkCore;

namespace Eventhandler.Features.Admin.Services;

public class AdminUserService : IAdminUserService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AdminUserService> _logger;

    public AdminUserService(ApplicationDbContext context, ILogger<AdminUserService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResultDto<AdminUserResponseDto>> GetAllUsersAsync(string? role = null, int page = 1, int pageSize = 20)
    {
        var query = _context.UserProfiles.AsQueryable();

        if (!string.IsNullOrEmpty(role) && Enum.TryParse<UserRole>(role, out var userRole))
            query = query.Where(u => u.Role == userRole);

        query = query.OrderByDescending(u => u.CreatedAt);

        var totalCount = await query.CountAsync();
        var users = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var userIds = users.Select(u => u.UserId).ToList();

        var favoriteCounts = await _context.Favorites
            .Where(f => userIds.Contains(f.UserId))
            .GroupBy(f => f.UserId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.UserId, x => x.Count);

        var commentCounts = await _context.Comments
            .Where(c => userIds.Contains(c.UserId))
            .GroupBy(c => c.UserId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.UserId, x => x.Count);

        var items = users.Select(u => MapToAdminDto(
            u,
            favoriteCounts.GetValueOrDefault(u.UserId, 0),
            commentCounts.GetValueOrDefault(u.UserId, 0)
        )).ToList();

        return new PagedResultDto<AdminUserResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AdminUserResponseDto?> GetUserByIdAsync(string userId)
    {
        var user = await _context.UserProfiles.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null) return null;

        var favoriteCount = await _context.Favorites.CountAsync(f => f.UserId == userId);
        var commentCount = await _context.Comments.CountAsync(c => c.UserId == userId);

        return MapToAdminDto(user, favoriteCount, commentCount);
    }

    public async Task<AdminUserResponseDto> UpdateUserRoleAsync(string userId, UpdateUserRoleDto dto)
    {
        var user = await _context.UserProfiles.FirstOrDefaultAsync(u => u.UserId == userId)
            ?? throw new KeyNotFoundException($"User {userId} not found");

        user.Role = dto.Role;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        _logger.LogInformation($"User {userId} role updated to {dto.Role}");

        var favoriteCount = await _context.Favorites.CountAsync(f => f.UserId == userId);
        var commentCount = await _context.Comments.CountAsync(c => c.UserId == userId);

        return MapToAdminDto(user, favoriteCount, commentCount);
    }

    public async Task<bool> DeleteUserAsync(string userId)
    {
        var user = await _context.UserProfiles.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null) return false;

        var hasFavorites = await _context.Favorites.AnyAsync(f => f.UserId == userId);
        var hasComments = await _context.Comments.AnyAsync(c => c.UserId == userId);

        if (hasFavorites || hasComments)
        {
            _logger.LogWarning($"User {userId} has favorites or comments, consider soft delete instead");
        }

        _context.UserProfiles.Remove(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"User {userId} deleted by admin");
        return true;
    }

    private static AdminUserResponseDto MapToAdminDto(UserProfile u, int favoriteCount, int commentCount)
    {
        return new AdminUserResponseDto
        {
            Id = u.Id,
            UserId = u.UserId,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = null, // Not stored in UserProfile, could be enriched
            City = u.City,
            Role = u.Role,
            ProfileCompleted = u.ProfileCompleted,
            CreatedAt = u.CreatedAt,
            FavoriteCount = favoriteCount,
            CommentCount = commentCount
        };
    }
}
