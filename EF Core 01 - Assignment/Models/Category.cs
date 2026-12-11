using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_01___Assignment.Models
{
    internal class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }


        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();


        public int? ParentCategoryId { get; set; }
        public Category? Parent { get; set; }
        public ICollection<Category> SubCategories { get; set; } = new HashSet<Category>();

    }
}
