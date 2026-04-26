    namespace Eventhandler.Middleware
    {
        public class UserContext
        {
            public string UserId { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public bool IsAuthenticated => !string.IsNullOrEmpty(UserId);
        }
    }
