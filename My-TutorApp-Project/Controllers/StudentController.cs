using My_TutorApp_Project.Data;
using My_TutorApp_Project.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace My_TutorApp_Project.Controllers
{
    /// <summary>
    /// Manages the core operations and views for users authenticated under the "Student" role.
    /// Provides access to the student's personal dashboard, lesson history, and educational materials.
    /// </summary>
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="StudentController"/> class.
        /// </summary>
        /// <param name="context">The database context used for entity operations and data retrieval.</param>
        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Renders the main dashboard for the student.
        /// Aggregates active enrollments, upcoming scheduled lessons, past lesson history (completed or cancelled), 
        /// and educational materials linked to the student's enrolled subjects.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> rendering the Index view with a <see cref="StudentDashboardViewModel"/>.</returns>
        /// <remarks>
        /// The current student's ID is securely extracted from the authentication claims. 
        /// Materials are filtered to ensure the student only sees resources assigned to subjects they are actively enrolled in.
        /// </remarks>
        public async Task<IActionResult> Index()
        {
            var studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var subjectIds = await _context.Enrollments
                .Where(e => e.StudentId == studentId)
                .Select(e => e.SubjectId)
                .ToListAsync();

            var viewModel = new StudentDashboardViewModel
            {
                Enrollments = await _context.Enrollments
                    .Include(e => e.Subject)
                    .Include(e => e.Tutor)
                    .Where(e => e.StudentId == studentId)
                    .ToListAsync(),

                UpcomingAppointments = await _context.Appointments
                    .Include(a => a.Tutor)
                    .Include(a => a.Subject)
                    .Where(a => a.StudentId == studentId && a.Status == AppointmentStatus.Scheduled)
                    .OrderBy(a => a.StartTime)
                    .ToListAsync(),

                PastAppointments = await _context.Appointments
                    .Include(a => a.Tutor)
                    .Include(a => a.Subject)
                    .Where(a => a.StudentId == studentId && a.Status != AppointmentStatus.Scheduled)
                    .OrderByDescending(a => a.StartTime)
                    .ToListAsync(),

                Materials = await _context.Materials
                    .Include(m => m.Subject)
                    .Include(m => m.Tutor)
                    .Where(m => subjectIds.Contains(m.SubjectId))
                    .OrderByDescending(m => m.CreatedAt)
                    .ToListAsync()
            };

            return View(viewModel);
        }
    }
}
