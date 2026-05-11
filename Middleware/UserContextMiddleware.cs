using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;

namespace Eventhandler.Middleware;

public class UserContextMiddleware(RequestDelegate next, ILogger<UserContextMiddleware> logger)
{
    public async Task Invoke(HttpContext context, CurrentUser currentUser)
    {
        var userId = context.Request.Headers["X-User-Id"].ToString();
        var role = context.Request.Headers["X-User-Role"].ToString();
        
        logger.LogInformation("UserContextMiddleware: Initial X-User-Id from header: '{UserId}'", userId);

        // If X-User-Id is not provided, try to extract from JWT token
        if (string.IsNullOrEmpty(userId))
        {
            var authHeader = context.Request.Headers["Authorization"].ToString();
            logger.LogInformation("UserContextMiddleware: Authorization header present: {HasAuth}", !string.IsNullOrEmpty(authHeader));
            
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length);
                logger.LogInformation("UserContextMiddleware: Token length: {TokenLength}", token.Length);
                
                try
                {
                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(token);
                    
                    // Log all claims for debugging
                    var claimTypes = string.Join(", ", jwtToken.Claims.Select(c => $"{c.Type}={c.Value}"));
                    logger.LogInformation("UserContextMiddleware: JWT Claims: {Claims}", claimTypes);
                    
                    // Try multiple claim types for user ID (both standard and custom)
                    var userIdClaims = new[] { "userId", "id", "sub", "nameid", ClaimTypes.NameIdentifier };
                    userId = jwtToken.Claims.FirstOrDefault(c => userIdClaims.Contains(c.Type))?.Value;
                    logger.LogInformation("UserContextMiddleware: Extracted userId from token: '{ExtractedUserId}'", userId);
                    
                    // Try multiple claim types for role
                    var roleClaims = new[] { "role", "roles", ClaimTypes.Role };
                    role = jwtToken.Claims.FirstOrDefault(c => roleClaims.Contains(c.Type))?.Value ?? "USER";
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "UserContextMiddleware: Failed to parse JWT token");
                }
            }
        }

        // Set default values
        userId ??= "0";
        role ??= "USER";

        logger.LogInformation("UserContextMiddleware: Final userId='{FinalUserId}', role='{FinalRole}'", userId, role);

        // Inject headers so controllers reading Request.Headers directly can see them
        context.Request.Headers["X-User-Id"] = userId;
        context.Request.Headers["X-User-Role"] = role;

        currentUser.Id = userId;
        currentUser.Role = role;

        await next(context);
    }
}