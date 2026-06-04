namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// A Data Transfer Object (DTO) representing the user's chat inbox view.
    /// </summary>
    public class InboxViewModel
    {
        /// <summary>
        /// A collection of available contacts. 
        /// For a Tutor, this contains their enrolled Students; for a Student, their assigned Tutors.
        /// </summary>
        public List<User> Contacts { get; set; } = new List<User>();
    }

    /// <summary>
    /// A Data Transfer Object (DTO) representing an active chat session between two users.
    /// </summary>
    public class ConversationViewModel
    {
        /// <summary>
        /// The user profile of the interlocutor (the person the current user is chatting with).
        /// </summary>
        public User TargetUser { get; set; } = null!;

        /// <summary>
        /// The complete chronological history of messages exchanged between the current user and the target user.
        /// </summary>
        public List<Message> Messages { get; set; } = new List<Message>();
    }
}
