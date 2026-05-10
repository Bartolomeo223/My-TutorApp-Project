using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class Material
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tytuł jest wymagany.")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Link (URL) jest wymagany.")]
        [Url(ErrorMessage = "Podaj prawidłowy adres URL.")]
        public string Url { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }

        public int TutorId { get; set; }
        public User? Tutor { get; set; }
    }
}
