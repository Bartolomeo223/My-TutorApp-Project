using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// Defines the possible lifecycle states of a scheduled lesson (appointment).
    /// Uses DataAnnotations to provide localized Polish names for UI rendering.
    /// </summary>
    public enum AppointmentStatus
    {
        /// <summary>
        /// The lesson is planned for the future and is currently active.
        /// </summary>
        [Display(Name = "Zaplanowane")]
        Scheduled,

        /// <summary>
        /// The lesson has successfully taken place. 
        /// Once in this state, tutors can typically assign grades and add notes.
        /// </summary>
        [Display(Name = "Zakończone")]
        Completed,

        /// <summary>
        /// The lesson was aborted or cancelled by either the tutor or the student.
        /// </summary>
        [Display(Name = "Odwołane")]
        Cancelled
    }

}