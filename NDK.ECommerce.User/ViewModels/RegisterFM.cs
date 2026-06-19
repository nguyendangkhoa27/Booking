using System.ComponentModel.DataAnnotations;

namespace NDK.ECommerce.Users.ViewModels
{
    public class RegisterFM
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }
    }
}
