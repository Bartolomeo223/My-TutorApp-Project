using My_TutorApp_Project.Data;
using My_TutorApp_Project.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace My_TutorApp_Project.Controllers
{
    [Authorize(Roles = "Tutor")] //Only for tutors
    public class TutorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TutorController(ApplicationDbContext context)
        {
            _context = context;
        }

        //Dashboard
        public async Task<IActionResult> Index()
        {
            var tutorId = GetCurrentUserId();

            var viewModel = new TutorDashboardViewModel
            {
                Subjects = await _context.Subjects.ToListAsync(),

                Enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Subject)
                .Where(e => e.TutorId == tutorId)
                .ToListAsync()
            };
            return View(viewModel);
        }

        //Add Subject
        [HttpPost]
        public async Task<IActionResult> AddSubject(string subjectName)
        {
            if (!string.IsNullOrWhiteSpace(subjectName))
            {
                var subject = new Subject { Name = subjectName };
                _context.Subjects.Add(subject);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        //Add Student - GET
        [HttpGet]
        public async Task<IActionResult> AddStudent()
        {
            var viewModel = new AddStudentViewModel
            {
                AvailableSubjects = await _context.Subjects.ToListAsync()
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(AddStudentViewModel model)
        {
            if (ModelState.IsValid)
            {
                //Email already exist?
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
                User student;

                if(existingUser != null)
                {
                    student = existingUser;
                }
                else
                {
                    student = new User
                    {
                        Name = model.Name,
                        LastName = model.LastName,
                        Email = model.Email,
                        Role = UserRole.Student,
                        PasswordHash = HashPassword(model.Password)
                    };
                    _context.Users.Add(student);
                    await _context.SaveChangesAsync();
                }
                //Make linkage: Tutor->Student->Subject
                var enrollment = new Enrollment
                {
                    TutorId = GetCurrentUserId(),
                    StudentId = student.Id,
                    SubjectId = model.SubjectId
                };
                _context.Enrollments.Add(enrollment);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            //If smth goes wrong reload list
            model.AvailableSubjects = await _context.Subjects.ToListAsync();
            return View(model);
        }

        //Support methods
        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
