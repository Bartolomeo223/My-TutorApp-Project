using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class AddMaterialViewModel
    {
        [Required(ErrorMessage = "Wybierz przedmiot.")]
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "Podaj tytuł materiału.")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Link (URL) jest wymagany.")]
        [Url(ErrorMessage = "Podaj prawidłowy adres URL.")]
        public string Url { get; set; } = string.Empty;

        public List<Subject> AvailableSubjects { get; set; } = new List<Subject>();
    }
}
