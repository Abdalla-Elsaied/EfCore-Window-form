using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreProject.Models
{
    public class CourseStudent
    {
        public int CourseId { get; set; }
        public int StudentId { get; set; }

        public Course Course { get; set; }
        public Student Student { get; set; }
    }
}
