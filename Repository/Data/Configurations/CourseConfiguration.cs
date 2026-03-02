using Core.Enteties;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Data.Configurations
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasOne(P => P.Teacher).WithMany().HasForeignKey(P => P.TeacherId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(P => P.GradeLevel).WithMany().HasForeignKey(P => P.GradeLevelId);
            builder.Property(P => P.Status).HasConversion<string>();
        }
    }
}
