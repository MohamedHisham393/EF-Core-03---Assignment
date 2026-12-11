using EF_Core_01___Assignment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_01___Assignment.Configurations
{
    internal class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.Price)
                .IsRequired()
                .HasPrecision(10, 2);

            builder.Property(x => x.Level)
                .HasConversion<string>()
                .HasMaxLength(100);

            builder.HasOne(x => x.Instructor).WithMany(d => d.Courses).HasForeignKey(n => n.InstructorId);

            builder.HasOne(x => x.Category).WithMany(d => d.Courses).HasForeignKey(n => n.CategoryId);
        }
    }
}
