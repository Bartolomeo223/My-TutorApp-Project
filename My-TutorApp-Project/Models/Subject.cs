using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
    }
}
