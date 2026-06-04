using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// Represents a single text message exchanged between a Tutor and a Student 
    /// within the platform's internal live chat system.
    /// </summary>
    public class Message
    {
        /// <summary>
        /// The unique primary key identifier for the message.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// The raw textual content of the message.
        /// Cannot be empty or null.
        /// </summary>
        [Required]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// The exact date and time the message was dispatched.
        /// Defaults to the current system time upon creation.
        /// </summary>
        public DateTime SentAt { get; set; } = DateTime.Now;

        /// <summary>
        /// A flag indicating whether the recipient has opened and viewed the message.
        /// False by default.
        /// </summary>
        public bool IsRead { get; set; } = false;

        /// <summary>
        /// The foreign key identifier of the <see cref="User"/> who sent the message.
        /// </summary>
        public int SenderId { get; set; }

        /// <summary>
        /// The navigation property linking to the sender's user account.
        /// </summary>
        public virtual User Sender { get; set; } = null!;

        /// <summary>
        /// The foreign key identifier of the <see cref="User"/> receiving the message.
        /// </summary>
        public int ReceiverId { get; set; }

        /// <summary>
        /// The navigation property linking to the recipient's user account.
        /// </summary>
        public virtual User Receiver { get; set; } = null!;
    }
}
