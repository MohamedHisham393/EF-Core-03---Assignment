using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace EF_Core_01___Assignment.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public CourseLevel Level { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedDate  { get; set; }


        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }


        public int CategoryId { get; set; }
        public Category Category { get; set; }


        public ICollection<Enrollment> CourseEnrollments { get; set; } = new HashSet<Enrollment>();
    }
}
