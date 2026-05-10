using My_TutorApp_Project.Data;
using My_TutorApp_Project.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace My_TutorApp_Project.Controllers
{ 

    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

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
