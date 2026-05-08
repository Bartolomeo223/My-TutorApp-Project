using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class CompleteLessonViewModel
    {
        public int AppointmentId { get; set; }

        //Information only for Tutors
        public string StudentName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;

        [Range(1, 6, ErrorMessage = "Ocena musi być wartością od 1 do 6.")]
        public int? Grade { get; set; }

        public string? TutorNotes { get; set; }
    }
}
