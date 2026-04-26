namespace Eventhandler.Middleware
{
    public interface IUserContextService
    {
        UserContext GetCurrentUser();
    }

    public class UserContextService : IUserContextService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContextService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public UserContext GetCurrentUser()
        {
            var context = _httpContextAccessor.HttpContext;
            return context?.Items["UserContext"] as UserContext ?? new UserContext();
        }
    }
}
