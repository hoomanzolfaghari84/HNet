using HNet.Auth.Models;
using Microsoft.AspNetCore.Identity;

namespace HNet.Auth.DTO
{
    public record UserDTO(Guid Id, string Email, string? UserName, IList<string> Roles)
    {
        public static async Task<UserDTO> FromApplicationUserAsync(ApplicationUser user, UserManager<ApplicationUser> userManager)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }
            if (userManager == null)
            {
                throw new ArgumentNullException(nameof(userManager));
            }

            var roles = await userManager.GetRolesAsync(user);

            return new UserDTO(
                Id: user.Id,
                Email: user.Email ?? string.Empty,
                UserName: user.UserName,
                Roles: roles
            );
        }

    }
}
