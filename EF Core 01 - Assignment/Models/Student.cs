using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_01___Assignment.Models
{
    internal class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }


        public ICollection<Enrollment> StudentEnrollments { get; set; } = new HashSet<Enrollment>();
    }
}
