namespace Eventhandler.Middleware.DTO;

public class UserContext
{
    public string UserId { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    // Propriétés calculées (get uniquement)
    public bool IsAdmin => Role == "ADMIN" || Role == "ROLE_ADMIN";
    public bool IsClient => Role == "CLIENT" || Role == "USER" || Role == "ROLE_USER";
    public bool IsAuthenticated => !string.IsNullOrEmpty(UserId);
}