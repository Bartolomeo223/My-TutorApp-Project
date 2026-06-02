using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using My_TutorApp_Project.Data;
using My_TutorApp_Project.Models;

namespace My_TutorApp_Project.Controllers
{
    [Authorize]//Access for every signed in user
    public class ChatController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChatController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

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
