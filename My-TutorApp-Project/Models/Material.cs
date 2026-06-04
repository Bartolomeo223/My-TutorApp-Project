using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// Represents an educational resource or reference material (such as an external web link, cloud drive document, or video) 
    /// shared by a Tutor for a specific Subject.
    /// </summary>
    public class Material
    {
        /// <summary>
        /// The unique primary key identifier for the material.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The display title of the educational material.
        /// This field is required and includes built-in validation.
        /// </summary>
        [Required(ErrorMessage = "Tytuł jest wymagany.")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// An optional, brief description providing context or instructions regarding the material.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// The direct hyperlink pointing to the external educational resource.
        /// Must be a properly formatted URL.
        /// </summary>
        [Required(ErrorMessage = "Link (URL) jest wymagany.")]
        [Url(ErrorMessage = "Podaj prawidłowy adres URL.")]
        public string Url { get; set; } = string.Empty;

        /// <summary>
        /// The exact date and time when the material was added to the platform.
        /// Defaults to the current system time.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // --- Navigation Properties ---

        /// <summary>
        /// The foreign key identifier of the <see cref="Subject"/> this material belongs to.
        /// </summary>
        public int SubjectId { get; set; }

        /// <summary>
        /// The navigation property linking to the associated academic subject.
        /// </summary>
        public Subject? Subject { get; set; }

        /// <summary>
        /// The foreign key identifier of the <see cref="User"/> (acting as a Tutor) who uploaded this material.
        /// </summary>
        public int TutorId { get; set; }

        /// <summary>
        /// The navigation property linking to the uploading tutor's user account.
        /// </summary>
        public User? Tutor { get; set; }
    }
}
