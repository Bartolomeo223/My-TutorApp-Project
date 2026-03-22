using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }
        public virtual User Student { get; set; } = null!;

        public int TutorId { get; set; }
        public virtual User Tutor { get; set; } = null!;

        public int SubjectId { get; set; }
        public virtual Subject Subject { get; set; } = null!;
    }
}
