using EF_Core_01___Assignment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_01___Assignment.Configurations
{
    internal class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(x => new { x.StudentId, x.CourseId });

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(x => x.FinalGrade)
                .HasPrecision(10, 2);

            builder.HasOne(x => x.Student).WithMany(d => d.StudentEnrollments).HasForeignKey(x => x.StudentId);

            builder.HasOne(x => x.Course).WithMany(d => d.CourseEnrollments).HasForeignKey(x => x.CourseId);

        }
    }
}
