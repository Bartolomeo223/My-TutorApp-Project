using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using My_TutorApp_Project.Data;
using My_TutorApp_Project.Models;

namespace My_TutorApp_Project.Controllers
{
    /// <summary>
    /// Controler responsible for managing the internal messaging system (chat)
    /// beetween Tutors and Students. Requires user authentication.
    /// </summary>
    [Authorize]//Access for every signed in user
    public class ChatController : Controller
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatController"/> class.
        /// </summary>
        /// <param name="context">The database context used for data presistence</param>
        public ChatController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Helper method to extract the unique identifier of the currently logged-in user and a target user.
        /// </summary>
        /// <returns>The unique intiger ID of the current user derived from security claims.</returns>
        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        /// <summary>
        /// Displays the user's inbox containing a list of distinct contacts.
        /// Tutors see students enrolled in thier classes; Students see thier assigned tutors.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> rendering the Index view with an <see cref="InboxViewModel"/>.</returns>
        //Inbox(contact choice)
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            List<User> contacts = new List<User>();

            if(userRole == "Tutor")
            {
                contacts = await _context.Enrollments
                    .Where(e => e.TutorId == userId)
                    .Select(e => e.Student)
                    .Distinct()
                    .ToListAsync();
            }
            else if (userRole == "Student")
            {
                contacts = await _context.Enrollments
                    .Where(e => e.StudentId == userId)
                    .Select(e => e.Tutor)
                    .Distinct()
                    .ToListAsync();
            }

            var viewModel = new InboxViewModel { Contacts = contacts };
            return View(viewModel);
        }

        /// <summary>
        /// Fetches and displays the chronological message history between the current user and a target user.
        /// Automatically marks any unread received messages in this conversation as read.
        /// </summary>
        /// <param name="id">The unique integer identifier of the user to chat with.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> rendering the Conversation view with a <see cref="ConversationViewModel"/>,
        /// or a <see cref="NotFoundResult"/> if the target user does not exist.
        /// </returns>
        //Chat window
        public async Task<IActionResult> Conversation(int id)
        {
            var currentUserId = GetCurrentUserId();
            var targetUser = await _context.Users.FindAsync(id);

            if (targetUser == null) return NotFound();

            var messages = await _context.Messages
                .Where(m => (m.SenderId == currentUserId && m.ReceiverId == id) ||
                (m.SenderId == id && m.ReceiverId == currentUserId))
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            var unreadMessages = messages.Where(m => m.ReceiverId == currentUserId && !m.IsRead).ToList();
            if(unreadMessages.Any())
            {
                foreach (var msg in unreadMessages) { msg.IsRead = true; }
                await _context.SaveChangesAsync();
            }

            var viewModel = new ConversationViewModel
            {
                TargetUser = targetUser,
                Messages = messages
            };

            return View(viewModel);
        }

        /// <summary>
        /// Persists a new text message to the database asynchronously.
        /// </summary>
        /// <param name="targetUserId">The unique integer identifier of the message recipient.</param>
        /// <param name="messageContent">The raw text content of the message.</param>
        /// <returns>A redirect action to refresh the current <see cref="Conversation(int)"/> view.</returns>
        /// <remarks>
        /// This method validates that the message content is not empty or whitespace before saving.
        /// </remarks>
        //Sending messages(POST)
        [HttpPost]
        public async Task<IActionResult> SendMessage(int targetUserId, string messageContent)
        {
            if (!string.IsNullOrWhiteSpace(messageContent))
            {
                var message = new Message
                {
                    SenderId = GetCurrentUserId(),
                    ReceiverId = targetUserId,
                    Content = messageContent,
                    SentAt = DateTime.Now,
                    IsRead = false
                };

                _context.Messages.Add(message);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Conversation", new { id = targetUserId });
        }
    }
}
