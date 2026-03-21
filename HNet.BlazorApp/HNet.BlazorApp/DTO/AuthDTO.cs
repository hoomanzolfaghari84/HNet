using System.ComponentModel.DataAnnotations;

namespace HNet.BlazorApp.DTO
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Invalid email address format!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required!")]
        public string Password { get; set; }
    }

    public class LoginResponse
    {
        public string Token { get; set; } 
    }

    public class RegisterRequest
    {
        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Invalid email address format!")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required!")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm password is required!")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string PasswordConfirm { get; set; } = string.Empty;
    }

}


