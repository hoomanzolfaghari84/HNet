using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace HNet.Auth.Models
{
    

    public class ApplicationRole : IdentityRole<Guid>
    {

        public static class Roles
        {
            public const string Admin = "Admin";
            public const string Member = "Member";
            public const string HNetService = "HNetService";
            public static readonly IList<string> RolesList = [Admin, Member, HNetService];
        }

        public ApplicationRole() { }
        public ApplicationRole(string roleName) : base(roleName) {  } // Admin can possibly create new roles so we wont force anything here


    }
}
