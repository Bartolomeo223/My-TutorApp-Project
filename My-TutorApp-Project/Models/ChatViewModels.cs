namespace My_TutorApp_Project.Models
{
    public class InboxViewModel
    {
        public List<User> Contacts { get; set; } = new List<User>();
    }
    public class ConversationViewModel
    {
        //Our interlocutor
        public User TargetUser { get; set; } = null!;

        //Complete message history beetwen sender and reciver
        public List<Message> Messages { get; set; } = new List<Message>();
    }
}
