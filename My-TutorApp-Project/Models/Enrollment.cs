using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// Represents an active association between a Student, a Tutor, and a specific Subject.
    /// This junction entity essentially defines a "class" or a tutoring relationship.
    /// </summary>
    public class Enrollment
    {
        /// <summary>
        /// The unique primary key identifier for the enrollment record.
        /// </summary>
        [Key]
        public int Id { get; set; }

        // --- Navigation Properties ---

        /// <summary>
        /// The foreign key identifier of the <see cref="User"/> enrolled as the Student.
        /// </summary>
        public int StudentId { get; set; }

        /// <summary>
        /// The navigation property linking to the Student's user account.
        /// </summary>
        public virtual User Student { get; set; } = null!;

        /// <summary>
        /// The foreign key identifier of the <see cref="User"/> assigned as the Tutor.
        /// </summary>
        public int TutorId { get; set; }

        /// <summary>
        /// The navigation property linking to the Tutor's user account.
        /// </summary>
        public virtual User Tutor { get; set; } = null!;

        /// <summary>
        /// The foreign key identifier of the <see cref="Subject"/> being taught.
        /// </summary>
        public int SubjectId { get; set; }

        /// <summary>
        /// The navigation property linking to the academic subject.
        /// </summary>
        public virtual Subject Subject { get; set; } = null!;
    }
}
