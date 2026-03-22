using System.ComponentModel.DataAnnotations;

namespace My_TutorApp_Project.Models
{
    public class Message
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;

        public int SenderId { get; set; }
        public virtual User Sender { get; set; } = null!;

        public int ReceiverId { get; set; }
        public virtual User Receiver { get; set; } = null!;
    }
}
