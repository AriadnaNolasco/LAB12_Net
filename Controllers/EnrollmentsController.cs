using LAB12.Models;
using LAB12.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAB12.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly SchoolContext _context;

        public EnrollmentsController(SchoolContext context)
        {
            _context = context;
        }

        [HttpPost]
        public string Insert(EnrollmentRequest request)
        {
            try
            {
                var student = _context.Students
                    .FirstOrDefault(x => x.StudentId == request.StudentId);

                if (student == null)
                    return "Student does not exist";

                var course = _context.Courses
                    .FirstOrDefault(x => x.CourseId == request.CourseId);

                if (course == null)
                    return "Course does not exist";

                var enrollment = new Enrollment
                {
                    StudentId = request.StudentId,
                    CourseId = request.CourseId,
                    EnrollmentDate = DateTime.Now,
                    Active = true
                };

                _context.Enrollments.Add(enrollment);
                _context.SaveChanges();

                return "Enrollment registered successfully";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
