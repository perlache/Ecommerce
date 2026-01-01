using System.ComponentModel.DataAnnotations;

namespace EcommerceNET.Models
{
    public class AdminLoginViewModel
    {
        [Required(ErrorMessage = "Le nom d'utilisateur est requis")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
