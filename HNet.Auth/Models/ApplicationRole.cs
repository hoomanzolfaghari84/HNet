using Microsoft.AspNetCore.Identity;

namespace HNet.Auth.Models
{
    public class ApplicationRole : IdentityRole<Guid>
    {
        public ApplicationRole() { }
        public ApplicationRole(string roleName) : base(roleName) {  }


    }
}
