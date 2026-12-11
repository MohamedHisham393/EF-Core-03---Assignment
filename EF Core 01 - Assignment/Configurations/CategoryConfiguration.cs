using System;
using System.Collections.Generic;
using System.Text;
using EF_Core_01___Assignment.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_01___Assignment.Configurations
{
    internal class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.HasMany(x => x.SubCategories).WithOne(d => d.Parent).HasForeignKey(n => n.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);  
        }
    }
}
