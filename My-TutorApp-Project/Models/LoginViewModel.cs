using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// A Data Transfer Object (DTO) used to capture and validate user credentials during the authentication process.
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>
        /// The user's email address.
        /// Required field with built-in format validation.
        /// </summary>
        [Required(ErrorMessage = "Podaj adres email.")]
        [EmailAddress(ErrorMessage = "Niepoprawny format adresu email.")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// The user's plaintext password entered in the login form.
        /// Required field; masked in the UI.
        /// </summary>
        [Required(ErrorMessage = "Podaj hasło.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
