using Eventhandler.Features.Client.Services;
using Eventhandler.Features.Company.Services;
using Eventhandler.Features.Company.DTOs;

namespace Eventhandler.Middleware;

public class ProfileVerificationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ProfileVerificationMiddleware> _logger;

    public ProfileVerificationMiddleware(RequestDelegate next, ILogger<ProfileVerificationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IUserProfileService userProfileService,
        ICompanyProfileService companyProfileService)  // ← Service pour Company
    {
        var userId = context.Request.Headers["X-User-Id"].ToString();
        var userRole = context.Request.Headers["X-User-Role"].ToString();

        // Nettoyer le rôle
        if (userRole.StartsWith("ROLE_"))
            userRole = userRole.Substring(5);
        userRole = string.IsNullOrEmpty(userRole) ? "CLIENT" : userRole.ToUpper();

        var path = context.Request.Path.ToString();

        // ========== ROUTES PUBLIQUES (aucune vérification) ==========
        var publicPaths = new[] {
            "/api/profile/complete",
            "/api/profile/exists",
            "/api/company/profile/complete",  // ← Route pour compléter profil company
            "/api/company/profile/exists",     // ← Route pour vérifier existence company
            "/api/auth/login",
            "/api/auth/register",
            "/login",
            "/register",
            "/health",
            "/ping",
            "/swagger"
        };

        if (publicPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
        {
            await _next(context);
            return;
        }

        // ========== PAS DE USER ID ==========
        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogWarning("No userId in headers, redirecting to login");
            context.Response.Redirect("/login");
            return;
        }

        // ========== VÉRIFICATION SELON LE RÔLE ==========
        switch (userRole)
        {
            case "CLIENT":
            case "USER":
                await HandleClientAccess(context, userId, path, userProfileService);
                break;

            case "COMPANY":
                await HandleCompanyAccess(context, userId, path, companyProfileService);
                break;

            case "ADMIN":
                _logger.LogWarning("Admin role not yet implemented for user {UserId}", userId);
                context.Response.Redirect("/login");
                return;

            default:
                _logger.LogWarning("Unknown role: {Role} for user {UserId}", userRole, userId);
                context.Response.Redirect("/login");
                return;
        }

        // Si on arrive ici, continuer
        await _next(context);
    }

    private async Task HandleClientAccess(
        HttpContext context,
        string userId,
        string path,
        IUserProfileService userProfileService)
    {
        _logger.LogInformation("Client access: UserId={UserId}, Path={Path}", userId, path);

        // Vérifier si le profil client existe
        var profileExists = await userProfileService.ProfileExistsAsync(userId);

        if (!profileExists)
        {
            _logger.LogInformation("Client {UserId} profile not found, redirecting to /register", userId);
            context.Response.Redirect("/register");
            return;
        }

        var profile = await userProfileService.GetProfileAsync(userId);

        if (profile?.ProfileCompleted != true)
        {
            _logger.LogInformation("Client {UserId} profile not completed, redirecting to /complete-profile", userId);
            context.Response.Redirect("/complete-profile");
            return;
        }

        // Routes client autorisées
        var allowedClientPaths = new[] {
            "/api/profile",
            "/api/event",
            "/api/client"
        };

        var isAllowedPath = allowedClientPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)) ||
                           path == "/" ||
                           path.StartsWith("/dashboard");

        if (!isAllowedPath)
        {
            _logger.LogWarning("Client {UserId} attempted to access restricted path: {Path}", userId, path);
            context.Response.StatusCode = 403;
            await context.Response.WriteAsJsonAsync(new { error = "Accès interdit - Zone réservée aux entreprises" });
            return;
        }

        _logger.LogInformation("Client {UserId} authorized", userId);
    }

    private async Task HandleCompanyAccess(
        HttpContext context,
        string userId,
        string path,
        ICompanyProfileService companyProfileService)
    {
        _logger.LogInformation("Company access: UserId={UserId}, Path={Path}", userId, path);

        // Vérifier si le profil company existe
        var profileExists = await companyProfileService.ProfileExistsAsync(userId);

        if (!profileExists)
        {
            _logger.LogInformation("Company {UserId} profile not found, redirecting to /register?role=COMPANY", userId);
            context.Response.Redirect("/register?role=COMPANY");
            return;
        }

        var profile = await companyProfileService.GetProfileAsync(userId);

        if (profile?.ProfileCompleted != true)
        {
            _logger.LogInformation("Company {UserId} profile not completed, redirecting to /complete-profile?role=COMPANY", userId);
            context.Response.Redirect("/complete-profile?role=COMPANY");
            return;
        }

        // Routes company autorisées
        var allowedCompanyPaths = new[] {
            "/api/company",
            "/api/company/events",
            "/api/event"
        };

        var isAllowedPath = allowedCompanyPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)) ||
                           path == "/" ||
                           path.StartsWith("/company-dashboard");

        if (!isAllowedPath)
        {
            _logger.LogWarning("Company {UserId} attempted to access restricted path: {Path}", userId, path);
            context.Response.StatusCode = 403;
            await context.Response.WriteAsJsonAsync(new { error = "Accès interdit - Cette zone est réservée aux clients" });
            return;
        }

        _logger.LogInformation("Company {UserId} authorized", userId);
    }
}

public static class ProfileVerificationMiddlewareExtensions
{
    public static IApplicationBuilder UseProfileVerification(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ProfileVerificationMiddleware>();
    }
}