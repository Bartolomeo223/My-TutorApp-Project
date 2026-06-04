using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// A Data Transfer Object (DTO) used to capture and validate new user data during the registration process.
    /// </summary>
    public class RegisterViewModel
    {
        /// <summary>
        /// The new user's first name.
        /// </summary>
        [Required(ErrorMessage = "Podaj imię.")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// The new user's last name.
        /// </summary>
        [Required(ErrorMessage = "Podaj nazwisko.")]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// The new user's email address. Must be unique within the system.
        /// </summary>
        [Required(ErrorMessage = "Podaj adres email.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// The new user's chosen password.
        /// Must meet the minimum length requirement for basic security.
        /// </summary>
        [Required(ErrorMessage = "Podaj hasło.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Hasło musi mieć minimum 6 znaków.")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Determines the access privileges assigned to the newly created account.
        /// Used primarily for demonstration or initial setup purposes.
        /// </summary>
        //For demonstracion
        public UserRole Role { get; set; }
    }
}
