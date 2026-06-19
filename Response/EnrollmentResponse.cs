namespace LAB12.Response
{
    public class EnrollmentResponse
    {
        public int EnrollmentId { get; set; }

        public int StudentId { get; set; }

        public string StudentName { get; set; }

        public int CourseId { get; set; }

        public string CourseName { get; set; }

        public DateTime EnrollmentDate { get; set; }

        public bool Active { get; set; }
    }
}
