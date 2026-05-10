namespace My_TutorApp_Project.Models
{
    public class TutorDashboardViewModel
    {
        public List<Subject> Subjects { get; set; } = new List<Subject>();
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
        public List<Material> Materials { get; set; } = new List<Material>();
    }
}
