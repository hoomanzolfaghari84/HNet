using HNet.Auth.Data;
using HNet.Auth.Models;
using HNet.Auth.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace HNet.Auth.Features
{
    public static class LoginUser
    {
        public record Request(string Email, string Password);

        public static void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("login", async (Request request,
                UserManager<ApplicationUser> userManager,
                IOptions<JwtSettings> jwtOptions
                ) => 
            {
                var jwtSettings = jwtOptions.Value;

                var user = await userManager.FindByEmailAsync(request.Email);

                if(user is null || ! await userManager.CheckPasswordAsync(user, request.Password))
                {
                    return Results.Unauthorized();
                }

                var roles = await userManager.GetRolesAsync(user);

                var signinKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtSettings.SecretKey!));
                
                var credentials = new SigningCredentials(signinKey, SecurityAlgorithms.HmacSha256);

                List<Claim> claims =
                [
                    new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new(JwtRegisteredClaimNames.Email, user.Email),
                    new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new(JwtRegisteredClaimNames.Nbf,
                        DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                        ClaimValueTypes.Integer64),
                    ..roles.Select(r => new Claim(ClaimTypes.Role, r))
                ];

                // claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(jwtSettings.ExpirationInMinutes),
                    SigningCredentials = credentials,
                    Issuer = jwtSettings.Issuer,
                    Audience = jwtSettings.Audience
                };

                var tokenHandler = new JsonWebTokenHandler();

                string accessToken = tokenHandler.CreateToken(tokenDescriptor);

                return Results.Ok(new {
                    AccessToken = accessToken,
                    ExpiresInMinutes = jwtSettings.ExpirationInMinutes
                });

            });
        }
    }
}
