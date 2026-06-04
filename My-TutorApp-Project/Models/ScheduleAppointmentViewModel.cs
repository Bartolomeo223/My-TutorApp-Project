using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class ScheduleAppointmentViewModel
    {
        [Required(ErrorMessage = "Wybierz ucznia.")]
        public int StudentId {  get; set; }

        [Required(ErrorMessage = "Podaj date i godzinę rozpoczęcia.")]
        public DateTime StartTime { get; set; } = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, 0, 0).AddDays(1);

        [Required(ErrorMessage = "Podaj temat zajęć.")]
        public string Topic { get; set; } = string.Empty;

        public List<User> AvailableStudents { get; set; } = new List<User>();

        [Required(ErrorMessage = "Wybierz przedmiot.")]
        public int SubjectId { get; set; }

        public List<Subject> AvailableSubjects { get; set; } = new List<Subject>();
    }
}
