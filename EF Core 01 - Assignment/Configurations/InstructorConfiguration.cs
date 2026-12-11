using EF_Core_01___Assignment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_01___Assignment.Configurations
{
    internal class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(d => d.FullName)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(d => d.Email).IsUnique();
            builder.Property(d => d.Email)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(d => d.Bio)
                .HasMaxLength(500);


        }
    }
}
