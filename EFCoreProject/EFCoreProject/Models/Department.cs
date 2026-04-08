using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreProject.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public int? ManagerId { get; set; }

        public string Name { get; set; }
        public string Location { get; set; }

        // Navigation
        public Instructor Manager { get; set; }
        public ICollection<Instructor> Instructors { get; set; }
        public ICollection<Course> Courses { get; set; }
    }
}
