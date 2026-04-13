using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class AddStudentViewModel
    {
        [Required(ErrorMessage = "Podaj imię ucznia.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj nazwisko ucznia.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj email ucznia.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Wybierz przedmiot.")]
        public int SubjectId { get; set; }

        //Password for student made by tutor
        [Required(ErrorMessage = "Podaj hasło startowe.")]
        [MinLength(6, ErrorMessage = "Hasło musi mieć min. 6 znaków.")]
        public string Password { get; set; } = string.Empty;

        //List of subjects
        public List<Subject> AvailableSubjects { get; set; } = new List<Subject>();
    }
}
