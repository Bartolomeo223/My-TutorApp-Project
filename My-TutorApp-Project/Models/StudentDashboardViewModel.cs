namespace My_TutorApp_Project.Models
{
    public class StudentDashboardViewModel
    {
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
