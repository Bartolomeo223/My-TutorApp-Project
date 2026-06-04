using My_TutorApp_Project.Models;
using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// Represents a scheduled tutoring session (lesson) between a Tutor and a Student.
    /// This is the core transactional entity of the platform, tracking time, topics, and post-lesson assessments.
    /// </summary>
    public class Appointment
    {
        /// <summary>
        /// The unique primary key identifier for the appointment.
        /// </summary>
        public int Id { get; set; }

        // --- Navigation Properties ---

        /// <summary>
        /// The foreign key identifier of the <see cref="User"/> acting as the Tutor.
        /// </summary>
        public int TutorId { get; set; }
        public User Tutor { get; set; }

        /// <summary>
        /// The foreign key identifier of the <see cref="User"/> attending as the Student.
        /// </summary>
        public int StudentId { get; set; }
        public User Student { get; set; }

        /// <summary>
        /// The foreign key identifier of the academic <see cref="Subject"/> being taught.
        /// </summary>
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

        // --- Appointment Details ---

        /// <summary>
        /// The exact date and time the lesson is scheduled to begin.
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// The exact date and time the lesson is scheduled to end.
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// A brief description or title outlining what will be covered during the lesson.
        /// </summary>
        public string Topic { get; set; } = string.Empty;

        /// <summary>
        /// The current lifecycle state of the lesson. Defaults to <see cref="AppointmentStatus.Scheduled"/>.
        /// </summary>
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

        // --- Post-Lesson Evaluation ---

        /// <summary>
        /// An optional grade assigned to the student by the tutor after the lesson is completed.
        /// Validated to be within the standard grading scale of 1 to 6.
        /// </summary>
        [Range(1, 6)]
        public int? Grade { get; set; }

        /// <summary>
        /// Optional private notes or feedback recorded by the tutor after the lesson.
        /// </summary>
        public string? TutorNotes { get; set; }
    }
}