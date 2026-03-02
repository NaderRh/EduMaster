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
    public class ExamConfiguration : IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {
            builder.HasOne(P => P.Course).WithMany().HasForeignKey(P => P.CourseId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(P => P.GradeLevel).WithMany().HasForeignKey(P => P.GradeLevelId).OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(P=>P.Attempts).WithOne(P=>P.Exam).HasForeignKey(P=>P.ExamId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(P => P.Questions).WithOne(P => P.Exam).HasForeignKey(P => P.ExamId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
