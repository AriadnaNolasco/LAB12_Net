using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LAB12.Models
{
    [Table("Course")]
    public class Course
    {
        public int CourseId { get; set; }

        public string Name { get; set; }

        public int InstructorId { get; set; }

        public bool Active { get; set; }

        [ForeignKey("InstructorId")]
        public virtual Instructor Instructor { get; set; }

        public virtual ICollection<Enrollment> Enrollments { get; set; }
    }
}
