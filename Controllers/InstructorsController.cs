using LAB12.Models;
using LAB12.Request;
using LAB12.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAB12.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class InstructorsController : ControllerBase
    {
        private readonly SchoolContext _context;

        public InstructorsController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public List<InstructorResponse> GetAll()
        {
            var instructors = _context.Instructors.ToList();

            var response = instructors.Select(instructor => new InstructorResponse
            {
                Name = instructor.Name,
                LastName = instructor.LastName,
            }).ToList();

            return response;
        }

        [HttpGet("{id}")]
        public InstructorResponse GetById(int id)
        {
            var instructor = _context.Instructors
                .FirstOrDefault(x => x.InstructorId == id);

            if (instructor == null)
                return null;

            return new InstructorResponse
            {
                Name = instructor.Name,
                LastName = instructor.LastName,
            };
        }

        [HttpPost]
        public string Insert(InstructorRequest request)
        {
            try
            {
                var instructor = new Instructor
                {
                    Name = request.Name,
                    LastName = request.LastName,
                    Active = true
                };

                _context.Instructors.Add(instructor);
                _context.SaveChanges();

                return "Instructor registered successfully";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
