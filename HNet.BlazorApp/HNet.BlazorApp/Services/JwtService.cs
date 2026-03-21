using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace HNet.BlazorApp.Services
{
    public class JwtService
    {
        private readonly ProtectedLocalStorage _protectedLocalStorage;

        public JwtService(ProtectedLocalStorage protectedLocalStorage)
        {
            _protectedLocalStorage = protectedLocalStorage;
        }

        public async Task SaveJwtToken(string token)
            => await _protectedLocalStorage.SetAsync("jwt_token", token);

        public async Task<string?> GetJwtToken()
        {
            var result = await _protectedLocalStorage.GetAsync<string>("jwt_token");
            return result.Success ? result.Value : null;
        }

        public async Task ClearToken()
            => await _protectedLocalStorage.DeleteAsync("jwt_token");

        public async Task<bool> HasRole(string roleName)
        {
            var token = await GetJwtToken();
            if (string.IsNullOrEmpty(token))
                return false;

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var roles = jwt.Claims
                .Where(c => c.Type == ClaimTypes.Role || c.Type == "role")
                .Select(c => c.Value);

            return roles.Contains(roleName, StringComparer.OrdinalIgnoreCase);
        }
    }
}
