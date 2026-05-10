namespace My_TutorApp_Project.Models
{
    public class StudentDashboardViewModel
    {
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        public List<Appointment> UpcomingAppointments { get; set; } = new List<Appointment>();

        public List<Appointment> PastAppointments { get; set; } = new List<Appointment>();

        public List<Material> Materials { get; set; } = new List<Material>();
    }
}
