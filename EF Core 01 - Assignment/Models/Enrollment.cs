using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_01___Assignment.Models
{
    internal class Enrollment
    {
        public DateTime EnrollmentDate { get; set; }
        public int ProgressPercentage { get; set; }
        public EnrollmentStatus Status { get; set; }
        public decimal? FinalGrade { get; set; }


        public int StudentId { get; set; }
        public Student Student { get; set; }


        public int CourseId { get; set; }
        public Course Course { get; set; }


    }
}
