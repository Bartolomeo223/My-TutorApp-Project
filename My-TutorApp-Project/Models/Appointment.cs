using My_TutorApp_Project.Models;
using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class Appointment
    {
        [Key]
        public int Id { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        [MaxLength(100)]
        public string Topic { get; set; } = string.Empty;

        public string? PrivateTutorNote { get; set; }

        public AppointmentStatus Status { get; set; }

        public int TutorId { get; set; }
        public virtual User Tutor { get; set; } = null!;

        public int StudentId { get; set; }
        public virtual User Student { get; set; } = null!;

        public int SubjectId { get; set; }
        public virtual Subject Subject { get; set; } = null!;
    }
}
