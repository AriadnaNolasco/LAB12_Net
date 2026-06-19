using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LAB12.Models
{
    [Table("Instructor")]
    public class Instructor
    {
        [Key]
        public int InstructorId { get; set; }

        public string Name { get; set; }

        public string LastName { get; set; }

        public bool Active { get; set; }

        public virtual ICollection<Course> Courses { get; set; }
    }
}
