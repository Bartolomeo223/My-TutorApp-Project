using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// A Data Transfer Object (DTO) used by Tutors to upload or link new educational resources 
    /// and assign them to a specific academic subject.
    /// </summary>
    public class AddMaterialViewModel
    {
        /// <summary>
        /// The unique identifier of the subject the material is being assigned to.
        /// Required to ensure students only see materials relevant to their enrollments.
        /// </summary>
        [Required(ErrorMessage = "Wybierz przedmiot.")]
        public int SubjectId { get; set; }

        /// <summary>
        /// The display title of the educational material.
        /// </summary>
        [Required(ErrorMessage = "Podaj tytuł materiału.")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// An optional, brief description providing context or instructions regarding the material.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// The direct hyperlink pointing to the external educational resource.
        /// Validated to ensure proper URL formatting.
        /// </summary>
        [Required(ErrorMessage = "Link (URL) jest wymagany.")]
        [Url(ErrorMessage = "Podaj prawidłowy adres URL.")]
        public string Url { get; set; } = string.Empty;

        /// <summary>
        /// A collection of subjects the tutor is currently enrolled in (teaching).
        /// Used to populate the dropdown selection menu in the user interface.
        /// </summary>
        public List<Subject> AvailableSubjects { get; set; } = new List<Subject>();
    }
}
