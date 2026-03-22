using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class Material
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        public string FilePath { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        public int SubjectId { get; set; }
        public virtual Subject Subject { get; set; } = null!;
    }
}
