using My_TutorApp_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace My_TutorApp_Project.Data
{
    /// <summary>
    /// The primary database context for the EduConnect application.
    /// Manages the entity objects during runtime and coordinates all database operations (CRUD) 
    /// via Entity Framework Core.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationDbContext"/> class.
        /// </summary>
        /// <param name="options">The configuration options for the DbContext, typically injected via dependency injection in Program.cs.</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the database set containing all registered users (Tutors and Students).
        /// </summary>
        public DbSet<User> Users { get; set; }

        /// <summary>
        /// Gets or sets the database set containing all available academic subjects.
        /// </summary>
        public DbSet<Subject> Subjects { get; set; }

        /// <summary>
        /// Gets or sets the database set representing the many-to-many relationships 
        /// between Tutors, Students, and Subjects.
        /// </summary>
        public DbSet<Enrollment> Enrollments { get; set; }

        /// <summary>
        /// Gets or sets the database set containing all scheduled, completed, or cancelled lessons.
        /// </summary>
        public DbSet<Appointment> Appointments { get; set; }

        /// <summary>
        /// Gets or sets the database set containing educational resources linked to subjects.
        /// </summary>
        public DbSet<Material> Materials { get; set; }

        /// <summary>
        /// Gets or sets the database set containing the internal chat history between users.
        /// </summary>
        public DbSet<Message> Messages { get; set; }

        /// <summary>
        /// Configures the database schema and relational constraints.
        /// Overrides the default entity mapping to prevent issues such as multiple cascade paths.
        /// </summary>
        /// <param name="modelBuilder">The builder being used to construct the model for this context.</param>
        /// <remarks>
        /// Specifically configures the following entities to restrict cascade deletion, 
        /// preventing SQL Server constraint errors and protecting historical data:
        /// - <see cref="Message"/> (Sender and Receiver)
        /// - <see cref="Appointment"/> (Tutor and Student)
        /// - <see cref="Enrollment"/> (Tutor and Student)
        /// </remarks>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Tutor)
                .WithMany(u => u.AppointmentsAsTutor)
                .HasForeignKey(a => a.TutorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Student)
                .WithMany(u => u.AppointmentsAsStudent)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Tutor)
                .WithMany(u => u.EnrollmentsAsTutor)
                .HasForeignKey(e => e.TutorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(u => u.EnrollmentsAsStudent)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}