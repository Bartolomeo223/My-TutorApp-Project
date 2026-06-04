using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// Represents a primary user within the EduConnect system. 
    /// This entity serves as the foundation for both Tutors and Students, 
    /// differentiated by the <see cref="Role"/> property.
    /// </summary>
    public class User
    {
        /// <summary>
        /// The unique primary key identifier for the user.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// The user's email address, serving as their unique login credential.
        /// Constrained to a maximum of 100 characters.
        /// </summary>
        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// The cryptographically hashed version of the user's password.
        /// Never stores plaintext passwords.
        /// </summary>
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// The user's first name.
        /// </summary>
        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// The user's last name.
        /// </summary>
        [Required, MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Defines the user's system privileges and interface access level (e.g., Tutor or Student).
        /// </summary>
        public UserRole Role { get; set; }

        /// <summary>
        /// A collection of enrollments where this user is acting as the Student.
        /// </summary>
        public virtual ICollection<Enrollment> EnrollmentsAsStudent { get; set; } = new List<Enrollment>();
        /// <summary>
        /// A collection of enrollments where this user is acting as the Tutor teaching a subject.
        /// </summary>
        public virtual ICollection<Enrollment> EnrollmentsAsTutor { get; set; } = new List<Enrollment>();
        /// <summary>
        /// A collection of scheduled or past lessons (appointments) where this user attends as the Student.
        /// </summary>
        public virtual ICollection<Appointment> AppointmentsAsStudent { get; set; } = new List<Appointment>();
        /// <summary>
        /// A collection of scheduled or past lessons (appointments) organized by this user acting as the Tutor.
        /// </summary>
        public virtual ICollection<Appointment> AppointmentsAsTutor { get; set; } = new List<Appointment>();
        /// <summary>
        /// A collection of internal chat messages sent by this user.
        /// </summary>
        public virtual ICollection<Message> SentMessages { get; set; } = new List<Message>();
        /// <summary>
        /// A collection of internal chat messages received by this user.
        /// </summary>
        public virtual ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
    }
}
