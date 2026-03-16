namespace HNet.Auth.DTO
{
    public record CreateUserCommand
    {

        public string Email { get; }
        public string UserName { get; }
        public string Password { get; }
        public string PasswordConfirme { get; }
        public IList<string> Roles { get; }

        public CreateUserCommand(string email, string userName, string password, string passwordConfirm, IList<string> roles)
        {
            Email = email;
            UserName = userName;
            Password = password;
            PasswordConfirme = passwordConfirm;
            Roles = roles;

            //foreach (var role in roles)
            //{
            //    if (!ApplicationRole.Roles.RolesList.Contains(role)) throw new Exception(Invalide)
            //}
        }


    }

}
