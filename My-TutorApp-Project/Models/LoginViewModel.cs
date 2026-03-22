using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Podaj adres email.")]
        [EmailAddress(ErrorMessage = "Niepoprawny format adresu email.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj hasło.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
