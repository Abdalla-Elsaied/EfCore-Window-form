using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreProject.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }

        // Navigation
        public Department Department { get; set; }
        public ICollection<Course> Courses { get; set; }
        public ICollection<CourseSession> Sessions { get; set; }
    }
}
