using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace HNet.BlazorApp.Services
{
    public class AuthTokenService
    {
        private readonly ProtectedLocalStorage _storage;

        // private const string Key = "auth_token"; // more efficient but we may have more than one token type for example.

        public AuthTokenService(ProtectedLocalStorage storage)
        {
            _storage = storage;
        }

        public async Task SaveTokenAsync(string token, string token_name = "jwt_token")
            => await _storage.SetAsync(token_name, token);

        public async Task<string?> GetTokenAsync(string token_name = "jwt_token")
        {
            var result = await _storage.GetAsync<string>(token_name);
            //return result.Success ? result.Value : null;
            return result.Value;
        }

        public async Task ClearTokenAsync(string token_name = "jwt_token")
            => await _storage.DeleteAsync(token_name);

        public async Task<bool> HasRole(string roleName)
        {
            var token = await GetTokenAsync();
            if (string.IsNullOrEmpty(token))
                return false;

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var roles = jwt.Claims
                .Where(c =>
                    //c.Type.EndsWith("role", StringComparison.OrdinalIgnoreCase))
                    c.Type == ClaimTypes.Role || c.Type == "role")
                .Select(c => c.Value);

            return roles.Contains(roleName, StringComparer.OrdinalIgnoreCase);
        }
    }
}
