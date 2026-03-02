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
    public class ExamAttemptConfiguration : IEntityTypeConfiguration<ExamAttempt>
    {
        public void Configure(EntityTypeBuilder<ExamAttempt> builder)
        {
            builder.HasOne(P=>P.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(P => P.StudentAnswers).WithOne(P=>P.ExamAttempt).HasForeignKey(x => x.ExamAttemptId).OnDelete(DeleteBehavior.Cascade);
            builder.Property(p => p.Status).HasConversion<string>();

        }
    }
}
