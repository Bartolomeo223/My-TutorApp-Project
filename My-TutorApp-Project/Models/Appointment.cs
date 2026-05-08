using My_TutorApp_Project.Models;
using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public int TutorId { get; set; }
        public User Tutor { get; set; }

        public int StudentId { get; set; }
        public User Student { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Topic { get; set; } = string.Empty;

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

        [Range(1, 6)]
        public int? Grade { get; set; }

        public string? TutorNotes { get; set; }
    }
}