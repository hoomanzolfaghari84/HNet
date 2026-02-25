using HNet.Auth.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using HNet.Auth.Data;
using System.Text;
using System.Security.Claims;

namespace HNet.Auth.Features
{
    public static class LoginUser
    {
        public record Request(String Email, String Password);

        public static void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("login", async (Request request,
                UserManager<ApplicationUser> userManager,
                // Use the options pattern
                IConfiguration configuration
                ) => 
            {
                var user = await userManager.FindByEmailAsync(request.Email);

                if(user is null || ! await userManager.CheckPasswordAsync(user, request.Password))
                {
                    return Results.Unauthorized();
                }

                var roles = await userManager.GetRolesAsync(user);

                var signinKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"]!));
                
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
                    Expires = DateTime.UtcNow.AddMinutes(configuration.GetValue<int>("Jwt:ExpirationInMinutes")),
                    SigningCredentials = credentials,
                    Issuer = configuration["Jwt:Issuer"],
                    Audience = configuration["Jwt:Audience"]
                };

                var tokenHandler = new JsonWebTokenHandler();

                string accessToken = tokenHandler.CreateToken(tokenDescriptor);

                return Results.Ok(new {
                    AccessToken = accessToken,
                    ExpiresInMinutes = configuration.GetValue<int>("Jwt:ExpirationInMinutes")
                });

            });
        }
    }
}
