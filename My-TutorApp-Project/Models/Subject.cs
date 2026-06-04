using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// Represents an academic subject or course offered within the platform.
    /// It acts as a central organizational entity linking tutors, students, and educational materials.
    /// </summary>
    public class Subject
    {
        /// <summary>
        /// The unique primary key identifier for the subject.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// The official name of the subject (e.g., "Mathematics", "Advanced Physics").
        /// Constrained to a maximum of 100 characters.
        /// </summary>
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// A collection of enrollment records linking this subject to specific tutors and their assigned students.
        /// </summary>
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        /// <summary>
        /// A collection of educational materials (e.g., external links, documents) assigned specifically to this subject.
        /// </summary>
        public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
    }
}
