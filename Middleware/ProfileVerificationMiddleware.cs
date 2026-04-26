using Eventhandler.Features.Client.Services;
using Eventhandler.Middleware.DTO;

namespace Eventhandler.Middleware;

public class ProfileVerificationMiddleware
{
    private readonly RequestDelegate _next;

    public ProfileVerificationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IUserProfileService profileService)
    {
        var userId = context.Request.Headers["X-User-Id"].ToString();
        var path = context.Request.Path.ToString();

        // Exclure les routes de register et API
        var excludedPaths = new[] {
            "/api/profile/complete",
            "/api/profile/exists",
            "/register",
            "/login",
            "/api/auth"
        };

        if (excludedPaths.Any(p => path.StartsWith(p)))
        {
            await _next(context);
            return;
        }

        // Vérifier le profil
        if (!string.IsNullOrEmpty(userId))
        {
            var exists = await profileService.ProfileExistsAsync(userId);

            if (!exists)
            {
                // Profil n'existe pas → Rediriger vers REGISTER
                context.Response.Redirect("/register");
                return;
            }

            var profile = await profileService.GetProfileAsync(userId);
            if (profile != null && !profile.ProfileCompleted)
            {
                // Profil existe mais non complété → Rediriger vers REGISTER
                context.Response.Redirect("/register");
                return;
            }

            // Profil existe et est complété → Continuer vers HOME
            await _next(context);
            return;
        }

        // Pas de userId → Rediriger vers LOGIN
        context.Response.Redirect("/login");
    }
}

public static class ProfileVerificationMiddlewareExtensions
{
    public static IApplicationBuilder UseProfileVerification(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ProfileVerificationMiddleware>();
    }
}