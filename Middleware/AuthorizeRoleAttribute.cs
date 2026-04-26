// Middleware/AuthorizeRoleAttribute.cs
using Eventhandler.Middleware.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Eventhandler.Middleware;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeRoleAttribute : Attribute, IAuthorizationFilter
{
    private readonly string[] _allowedRoles;

    public AuthorizeRoleAttribute(params string[] allowedRoles)
    {
        _allowedRoles = allowedRoles;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var userContext = context.HttpContext.Items["UserContext"] as UserContext;

        if (userContext == null || !userContext.IsAuthenticated)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        if (_allowedRoles.Any() && !_allowedRoles.Contains(userContext.Role, StringComparer.OrdinalIgnoreCase))
        {
            context.Result = new ForbidResult();
            return;
        }
    }
}