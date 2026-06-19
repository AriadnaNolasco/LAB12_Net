using LAB12.Models;
using LAB12.Request;
using LAB12.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAB12.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly SchoolContext _context;

        public StudentsController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public List<StudentResponse> GetAll()
        {
            var students = _context.Students.ToList();

            var response = students.Select(student => new StudentResponse
            {
                
                Name = student.Name,
                LastName = student.LastName,
                Phone = student.Phone,
                
            }).ToList();

            return response;
        }

        [HttpGet("{id}")]
        public StudentResponse GetById(int id)
        {
            var student = _context.Students.FirstOrDefault(x => x.StudentId == id);

            if (student == null)
                return null;

            return new StudentResponse
            {
                
                Name = student.Name,
                LastName = student.LastName,
                Phone = student.Phone,
                
            };
        }

        [HttpPost]
        public string Insert(StudentRequest request)
        {
            try
            {
                var student = new Student
                {
                    Name = request.Name,
                    LastName = request.LastName,
                    Phone = request.Phone,
                    Active = true
                };

                _context.Students.Add(student);
                _context.SaveChanges();

                return "Student registered successfully";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
