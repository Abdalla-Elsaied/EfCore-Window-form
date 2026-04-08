using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreProject.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }

        // Navigation
        public ICollection<CourseStudent> CourseStudents { get; set; }
        public ICollection<CourseSessionAttendance> Attendances { get; set; }
    }
}
