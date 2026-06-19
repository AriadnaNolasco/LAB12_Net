using LAB12.Models;
using Microsoft.EntityFrameworkCore;

namespace LAB12.Models
{
    public class SchoolContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=LAB1508-23\\SQLEXPRESS; Database=LAB12DB; " +
                "Integrated Security=True;Trust Server Certificate=True ");
        }
        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }

        public DbSet<Instructor> Instructors { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Enrollment> Enrollments { get; set; }

        public DbSet<Payment> Payments { get; set; }
    }
}
