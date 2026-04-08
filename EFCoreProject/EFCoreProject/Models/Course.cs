using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreProject.Models
{
    public class Course
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public int InstructorId { get; set; }

        public int Duration { get; set; }
        public string Name { get; set; }

        // Navigation
        public Department Department { get; set; }
        public Instructor Instructor { get; set; }

        public ICollection<CourseSession> Sessions { get; set; }
        public ICollection<CourseStudent> CourseStudents { get; set; }
    }
}
