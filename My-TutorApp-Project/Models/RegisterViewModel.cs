using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Podaj imię.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj nazwisko.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj adres email.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj hasło.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Hasło musi mieć minimum 6 znaków.")]
        public string Password { get; set; } = string.Empty;

        //For demonstracion
        public UserRole Role { get; set; }
    }
}
