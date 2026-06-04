using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// A Data Transfer Object (DTO) used by Tutors to finalize a scheduled lesson (appointment).
    /// Captures the tutor's assessment, including an optional grade and private notes.
    /// </summary>
    public class CompleteLessonViewModel
    {
        /// <summary>
        /// The unique identifier of the appointment being completed.
        /// Required to link the feedback to the correct lesson record.
        /// </summary>
        public int AppointmentId { get; set; }

        /// <summary>
        /// The full name of the student attending the lesson.
        /// Used strictly for UI display purposes to provide context to the Tutor.
        /// </summary>
        public string StudentName { get; set; } = string.Empty;

        /// <summary>
        /// The name of the subject taught during the lesson.
        /// Used strictly for UI display purposes to provide context to the Tutor.
        /// </summary>
        public string SubjectName { get; set; } = string.Empty;

        /// <summary>
        /// An optional grade assigned to the student for their performance during the lesson.
        /// Validated to be within a standard grading scale (e.g., 1 to 6).
        /// </summary>
        [Range(1, 6, ErrorMessage = "Ocena musi być wartością od 1 do 6.")]
        public int? Grade { get; set; }

        /// <summary>
        /// Optional private notes or feedback written by the tutor regarding the lesson.
        /// </summary>
        public string? TutorNotes { get; set; }
    }
}
