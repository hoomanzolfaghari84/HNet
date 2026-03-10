using HNet.Auth.Data;
using HNet.Auth.Models;
using Microsoft.AspNetCore.Identity;

namespace HNet.Auth.Features
{
    public static class RegisterUser
    {

        public record Request(string Email, string Password);

        public static void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("register", async (
                Request request,
                ApplicationDbContext dbContext,
                UserManager<ApplicationUser> userManager
                ) =>
            {
                using var transaction = await dbContext.Database.BeginTransactionAsync();

                var user = new ApplicationUser()
                {
                    UserName = request.Email,
                    Email = request.Email
                };

                IdentityResult identityResult = await userManager.CreateAsync(user, request.Password);

                if (!identityResult.Succeeded)
                {
                    return Results.BadRequest(identityResult.Errors);
                }

                // await userManager.AddToRoleAsync(user, )
                
                await transaction.CommitAsync();
                return Results.Ok();
            });
        }

    }
}
