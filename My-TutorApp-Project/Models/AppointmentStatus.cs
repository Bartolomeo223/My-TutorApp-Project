using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public enum AppointmentStatus
    {
        [Display(Name = "Zaplanowane")]
        Scheduled,

        [Display(Name = "Zakończone")]
        Completed,

        [Display(Name = "Odwołane")]
        Cancelled
    }

}