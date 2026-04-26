using Eventhandler.Middleware.DTO;

namespace Eventhandler.Middleware;

public class UserContextMiddleware
{
    private readonly RequestDelegate _next;

    public UserContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var userId = context.Request.Headers["X-User-Id"].ToString();
        var userRole = context.Request.Headers["X-User-Role"].ToString();

        // Nettoyer le rôle
        if (userRole.StartsWith("ROLE_"))
            userRole = userRole.Substring(5);

        userRole = string.IsNullOrEmpty(userRole) ? "CLIENT" : userRole.ToUpper();

        var userContext = new UserContext
        {
            UserId = userId,
            Role = userRole
        };

        context.Items["UserContext"] = userContext;

        // Vérification ADMIN pour routes protégées
        var path = context.Request.Path.ToString();

        if (path.StartsWith("/api/admin") && userContext.Role != "ADMIN")
        {
            context.Response.StatusCode = 403;
            await context.Response.WriteAsJsonAsync(new { error = "Accès interdit - Admin requis" });
            return;
        }

        await _next(context);
    }
}

public static class UserContextMiddlewareExtensions
{
    public static IApplicationBuilder UseUserContext(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<UserContextMiddleware>();
    }
}