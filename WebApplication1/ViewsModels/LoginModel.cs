using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    public class LoginModel
    {
        [Required]
        public string Login { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
