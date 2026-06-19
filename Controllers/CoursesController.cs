using LAB12.Models;
using LAB12.Request;
using LAB12.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LAB12.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly SchoolContext _context;

        public CoursesController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public List<CourseResponse> GetAll()
        {
            var response = _context.Courses
                .Include(x => x.Instructor)
                .Select(course => new CourseResponse
                {
                
                    Name = course.Name,
                   
                    InstructorName = course.Instructor.Name + " " + course.Instructor.LastName,
                    
                }).ToList();

            return response;
        }

        [HttpGet("{id}")]
        public CourseResponse GetById(int id)
        {
            var course = _context.Courses
                .Include(x => x.Instructor)
                .FirstOrDefault(x => x.CourseId == id);

            if (course == null)
                return null;

            return new CourseResponse
            {
                
                Name = course.Name,
                
                InstructorName = course.Instructor.Name + " " + course.Instructor.LastName,
                
            };
        }

        [HttpPost]
        public string Insert(CourseRequest request)
        {
            try
            {
                var instructor = _context.Instructors
                    .FirstOrDefault(x => x.InstructorId == request.InstructorId);

                if (instructor == null)
                    return "Instructor does not exist";

                var course = new Course
                {
                    Name = request.Name,
                    InstructorId = request.InstructorId,
                    Active = true
                };

                _context.Courses.Add(course);
                _context.SaveChanges();

                return "Course created successfully";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
