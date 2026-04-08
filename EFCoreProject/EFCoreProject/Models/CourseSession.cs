using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreProject.Models
{
    public class CourseSession
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int InstructorId { get; set; }

        public DateTime Date { get; set; }
        public string Title { get; set; }

        // Navigation
        public Course Course { get; set; }
        public Instructor Instructor { get; set; }
        public ICollection<CourseSessionAttendance> Attendances { get; set; }
    }
}
