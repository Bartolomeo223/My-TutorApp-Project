namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// A Data Transfer Object (DTO) used to aggregate and deliver data to the Tutor's main dashboard view.
    /// Acts as a wrapper containing all necessary collections for the tutor's daily operations.
    /// </summary>
    public class TutorDashboardViewModel
    {
        /// <summary>
        /// A collection of academic subjects available or assigned to the tutor.
        /// </summary>
        public List<Subject> Subjects { get; set; } = new List<Subject>();

        /// <summary>
        /// A collection of active enrollments representing the tutor's current students and their respective subjects.
        /// </summary>
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        /// <summary>
        /// A collection of the tutor's scheduled and past lessons (appointments).
        /// </summary>
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();

        /// <summary>
        /// A collection of educational materials uploaded and shared by the tutor.
        /// </summary>
        public List<Material> Materials { get; set; } = new List<Material>();
    }
}
