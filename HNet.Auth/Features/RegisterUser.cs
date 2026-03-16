using HNet.Auth.Data;
using HNet.Auth.Models;
using Microsoft.AspNetCore.Identity;

namespace HNet.Auth.Features
{
    public static class RegisterUser
    {

        public record Request(string Email, string Password, string PasswordConfirm); // TODO add password confirm, add email confirm, add credentials

        public static void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("register", async (
                Request request,
                ApplicationDbContext dbContext,
                UserManager<ApplicationUser> userManager
                ) =>
            {

                if (request.Password != request.PasswordConfirm)
                {
                    return Results.BadRequest("Passwords do not match.");
                }

                //using var transaction = await dbContext.Database.BeginTransactionAsync();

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

                IdentityResult addToRoleResult = await userManager.AddToRoleAsync(user, ApplicationRole.Roles.Member);

                if (!addToRoleResult.Succeeded)
                {
                    return Results.BadRequest(addToRoleResult.Errors.Select(e => e.Description));
                }
                dbContext.SaveChanges();
                //await transaction.CommitAsync();
                return Results.Ok();
            });
        }

    }
}
