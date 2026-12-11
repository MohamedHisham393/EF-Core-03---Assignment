using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_01___Assignment.Models
{
    internal class Instructor
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? Bio { get; set; }
        public DateTime JoinedDate { get; set; }

        public ICollection<Course> Courses { get; set; } = new HashSet<Course> ();
    }
}
