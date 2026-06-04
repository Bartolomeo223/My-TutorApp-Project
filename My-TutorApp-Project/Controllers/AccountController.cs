using My_TutorApp_Project.Data;
using My_TutorApp_Project.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace My_TutorApp_Project.Controllers
{
    /// <summary>
    /// Manages user authentication and authorization logic, including registration, login, and logout functionalities.
    /// Handles the creation of secure authentication cookies.
    /// </summary>
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountController"/> class.
        /// </summary>
        /// <param name="context">The database context required for verifying and creating user credentials.</param>
        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Renders the user registration form.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> rendering the Register view.</returns>
        // Registration
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        /// <summary>
        /// Processes the registration form. Checks for email uniqueness, hashes the provided password, 
        /// and saves the new user to the database.
        /// </summary>
        /// <param name="model">The data model containing the user's personal information and chosen credentials.</param>
        /// <returns>A redirection to the Login page upon success, or re-renders the registration form with error messages if validation fails.</returns>
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Email already exist?
                if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "Ten email jest już zajęty.");
                    return View(model);
                }

                var user = new User
                {
                    Name = model.Name,
                    LastName = model.LastName,
                    Email = model.Email,
                    Role = model.Role, 
                    // Using hashing SHA256.
                    PasswordHash = HashPassword(model.Password)
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return RedirectToAction("Login");
            }
            return View(model);
        }

        /// <summary>
        /// Renders the user login form.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> rendering the Login view.</returns>
        // Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Processes the login credentials. If verified, creates an authentication cookie containing user claims 
        /// and intelligently redirects the user based on their assigned role (Tutor or Student).
        /// </summary>
        /// <param name="model">The data model containing the user's email and plaintext password.</param>
        /// <returns>
        /// A redirection to the appropriate Role Dashboard upon successful authentication. 
        /// If authentication fails, re-renders the Login view with an error message.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var hashedInput = HashPassword(model.Password);

                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == model.Email && u.PasswordHash == hashedInput);

                if (user != null)
                {
                    // Crreating "User ID" for cookies
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim(ClaimTypes.Name, $"{user.Name} {user.LastName}"),
                        new Claim(ClaimTypes.Role, user.Role.ToString())
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    // User login
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    if (user.Role.ToString() == "Tutor")
                    {
                        return RedirectToAction("Index", "Tutor");
                    }
                    else if (user.Role.ToString() == "Student")
                    {
                        return RedirectToAction("Index", "Student");
                    }

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Nieprawidłowy email lub hasło.");
            }
            return View(model);
        }

        /// <summary>
        /// Logs the user out by invalidating and destroying the authentication cookie.
        /// </summary>
        /// <returns>A redirection to the Login page.</returns>
        // Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        /// <summary>
        /// Cryptographically hashes a plaintext password using the SHA-256 algorithm.
        /// </summary>
        /// <param name="password">The plaintext password to be hashed.</param>
        /// <returns>A Base64 encoded string representing the cryptographic hash.</returns>
        /// <remarks>
        /// Note: While SHA-256 is strong, for enterprise-grade applications, algorithms involving salting and multiple iterations (like BCrypt or PBKDF2) are generally recommended.
        /// </remarks>
        // Support method for hashing password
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