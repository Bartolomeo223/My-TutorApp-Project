using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        public UserRole Role { get; set; }

        public virtual ICollection<Enrollment> EnrollmentsAsStudent { get; set; } = new List<Enrollment>();
        public virtual ICollection<Enrollment> EnrollmentsAsTutor { get; set; } = new List<Enrollment>();
        public virtual ICollection<Appointment> AppointmentsAsStudent { get; set; } = new List<Appointment>();
        public virtual ICollection<Appointment> AppointmentsAsTutor { get; set; } = new List<Appointment>();
        public virtual ICollection<Message> SentMessages { get; set; } = new List<Message>();
        public virtual ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
    }
}
