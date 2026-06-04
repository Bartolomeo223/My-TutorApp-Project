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
    /// <summary>
    /// Manages the core operations for users authenticated under the "Tutor" role.
    /// Responsibilities include managing students, scheduling appointments, sharing materials, and grading.
    /// </summary>
    [Authorize(Roles = "Tutor")] //Only for tutors
    public class TutorController : Controller
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="TutorController"/> class.
        /// </summary>
        /// <param name="context">The database context used for entity operations.</param>
        public TutorController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Renders the tutor's dashboard, displaying subjects, enrolled students, upcoming appointments, and shared materials.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> rendering the Index view with a <see cref="TutorDashboardViewModel"/>.</returns>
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

        /// <summary>
        /// Creates a new academic subject and adds it to the database.
        /// </summary>
        /// <param name="subjectName">The name of the subject to be added.</param>
        /// <returns>A redirection to the tutor dashboard.</returns>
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

        /// <summary>
        /// Displays the form for registering a new student and creating an enrollment record.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> rendering the AddStudent view populated with available subjects.</returns>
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

        /// <summary>
        /// Processes the submission of the student registration form.
        /// If the student does not exist, a new user account is created. Subsequently, the student is enrolled in the specified subject under the current tutor.
        /// </summary>
        /// <param name="model">The data model containing student details and the chosen subject.</param>
        /// <returns>A redirection to the dashboard on success, or re-renders the form if validation fails.</returns>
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

        /// <summary>
        /// Displays the form for scheduling a new lesson (appointment).
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> rendering the ScheduleAppointment view with the tutor's students and subjects.</returns>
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

        /// <summary>
        /// Processes the appointment scheduling form and saves a new lesson to the database.
        /// </summary>
        /// <param name="model">The data model containing details such as start time, selected student, and topic.</param>
        /// <returns>A redirection to the dashboard on success, or re-renders the form if validation fails.</returns>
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

        /// <summary>
        /// Displays the form allowing a tutor to provide feedback and a grade for a scheduled lesson.
        /// </summary>
        /// <param name="id">The unique identifier of the appointment.</param>
        /// <returns>An <see cref="IActionResult"/> rendering the CompleteLesson view, or NotFound if the appointment is invalid.</returns>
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

        /// <summary>
        /// Updates the appointment status to Completed and saves the tutor's grade and notes.
        /// </summary>
        /// <param name="model">The data model containing the submitted grade and optional notes.</param>
        /// <returns>A redirection to the dashboard on success, or re-renders the form if validation fails.</returns>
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

        /// <summary>
        /// Displays the form to add an educational material (e.g., external link) assigned to a subject.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> rendering the AddMaterial view with the tutor's enrolled subjects.</returns>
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

        /// <summary>
        /// Processes the form submission to add a new educational material into the system.
        /// </summary>
        /// <param name="model">The data model containing the URL, title, and selected subject ID.</param>
        /// <returns>A redirection to the dashboard on success, or re-renders the form if validation fails.</returns>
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
        /// <summary>
        /// Retrieves the ID of the authenticated user making the HTTP request.
        /// </summary>
        /// <returns>The unique integer ID of the tutor.</returns>
        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        /// <summary>
        /// Creates a SHA256 cryptographic hash of a raw text password.
        /// </summary>
        /// <param name="password">The plaintext password.</param>
        /// <returns>A Base64 encoded string representing the hashed password.</returns>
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
