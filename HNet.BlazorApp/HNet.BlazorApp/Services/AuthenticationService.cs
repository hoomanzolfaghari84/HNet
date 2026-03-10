namespace HNet.BlazorApp.Services
{
    public class AuthenticationService
    {
        public sealed class LoginRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }
        public sealed class RegisterRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }
    }
}
