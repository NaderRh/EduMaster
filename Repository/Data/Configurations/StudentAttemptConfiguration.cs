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
    public class StudentAttemptConfiguration : IEntityTypeConfiguration<StudentExamAttemp>
    {
        public void Configure(EntityTypeBuilder<StudentExamAttemp> builder)
        {
            builder.HasOne(P => P.Student).WithMany().HasForeignKey(P => P.StudentId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(P => P.Exam).WithMany().HasForeignKey(P => P.ExamId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
