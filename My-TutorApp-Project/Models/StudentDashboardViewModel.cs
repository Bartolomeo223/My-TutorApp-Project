namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// A Data Transfer Object (DTO) used to aggregate and deliver personalized data to the Student's main dashboard view.
    /// Separates upcoming and past lessons for better UI presentation.
    /// </summary>
    public class StudentDashboardViewModel
    {
        /// <summary>
        /// A collection of the student's active enrollments, detailing their assigned tutors and subjects.
        /// </summary>
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        /// <summary>
        /// A collection of scheduled, future lessons that the student needs to attend.
        /// </summary>
        public List<Appointment> UpcomingAppointments { get; set; } = new List<Appointment>();

        /// <summary>
        /// A collection of past lessons (either completed or cancelled) serving as the student's learning history.
        /// </summary>
        public List<Appointment> PastAppointments { get; set; } = new List<Appointment>();

        /// <summary>
        /// A collection of educational resources made available to the student by their assigned tutors.
        /// </summary>
        public List<Material> Materials { get; set; } = new List<Material>();
    }
}
