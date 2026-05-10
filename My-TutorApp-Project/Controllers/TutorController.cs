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
                .ToListAsync(),

                Appointments = await _context.Appointments
                .Include(a => a.Student)
                .Include(a => a.Subject)
                .Where(a => a.TutorId == tutorId)
                .OrderBy(a => a.StartTime)
                .ToListAsync(),

                Materials = await _context.Materials
                .Include(m => m.Subject)
                .Where(m => m.TutorId == tutorId)
                .OrderByDescending(m => m.CreatedAt)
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

        //Appointment planning (GET)
        [HttpGet]
        public async Task<IActionResult> ScheduleAppointment()
        {
            var tutorId = GetCurrentUserId();

            //Only student assigned to tutor
            var myStudents = await _context.Enrollments
                .Where(e => e.TutorId == tutorId)
                .Select(e => e.Student)
                .Distinct()
                .ToListAsync();

            //Subject connected to tutor
            var mySubjects = await _context.Subjects.ToListAsync();

            var viewModel = new ScheduleAppointmentViewModel
            {
                AvailableStudents = myStudents,
                AvailableSubjects = mySubjects
            };

            return View(viewModel);
        }

        //Appointment planning (POST)
        [HttpPost]
        public async Task<IActionResult> ScheduleAppointment(ScheduleAppointmentViewModel model)
        {
            if(ModelState.IsValid)
            {
                var appointment = new Appointment
                {
                    TutorId = GetCurrentUserId(),
                    StudentId = model.StudentId,
                    SubjectId = model.StudentId,
                    StartTime = model.StartTime,
                    //one hour is default time for single lesson
                    EndTime = model.StartTime.AddHours(1),
                    Topic = model.Topic
                };

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            var tutorId = GetCurrentUserId();

            //if error occur, upload students/subject list again
            model.AvailableStudents = await _context.Enrollments
                .Where(e => e.TutorId == tutorId)
                .Select(e => e.Student)
                .Distinct()
                .ToListAsync();

            model.AvailableSubjects = await _context.Subjects.ToListAsync();

            return View(model);
        }

        //Closing lesson GET
        [HttpGet]
        public async Task<IActionResult> CompleteLesson(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Student)
                .Include(a => a.Subject)
                .FirstOrDefaultAsync(a => a.Id == id && a.TutorId == GetCurrentUserId());

            if (appointment == null || appointment.Status != AppointmentStatus.Scheduled)
            {
                return NotFound();
            }

            var viewModel = new CompleteLessonViewModel
            {
                AppointmentId = appointment.Id,
                StudentName = $"{appointment.Student.Name}{appointment.Student.LastName}",
                SubjectName = appointment.Subject.Name
            };

            return View(viewModel);
        }

        //Closing lesson POST
        [HttpPost]
        public async Task<IActionResult> CompleteLesson(CompleteLessonViewModel model)
        {
            if(ModelState.IsValid)
            {
                var appointment = await _context.Appointments
                    .FirstOrDefaultAsync(a => a.Id == model.AppointmentId && a.TutorId == GetCurrentUserId());

                if(appointment != null)
                {
                    //update data
                    appointment.Status = AppointmentStatus.Completed;
                    appointment.Grade = model.Grade;
                    appointment.TutorNotes = model.TutorNotes;

                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
            }
            return View(model);
        }

        //Add Material GET
        [HttpGet]
        public async Task<IActionResult> AddMaterial()
        {
            var tutorId = GetCurrentUserId();

            var mySubjects = await _context.Enrollments
                .Where(e => e.TutorId == tutorId)
                .Select(e => e.Subject)
                .Distinct()
                .ToListAsync();

            var viewModel = new AddMaterialViewModel
            {
                AvailableSubjects = mySubjects
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddMaterial(AddMaterialViewModel model)
        {
            if(ModelState.IsValid)
            {
                var material = new Material
                {
                    SubjectId = model.SubjectId,
                    TutorId = GetCurrentUserId(),
                    Title = model.Title,
                    Description = model.Description,
                    Url = model.Url,
                    CreatedAt = DateTime.Now
                };

                _context.Materials.Add(material);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            var tutorId = GetCurrentUserId();
            model.AvailableSubjects = await _context.Enrollments
                .Where(e => e.TutorId == tutorId)
                .Select (e => e.Subject)
                .Distinct()
                .ToListAsync();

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
