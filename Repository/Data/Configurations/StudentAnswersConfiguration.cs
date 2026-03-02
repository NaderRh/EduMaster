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
    public class StudentAnswersConfiguration : IEntityTypeConfiguration<StudentAnswer>
    {
        public void Configure(EntityTypeBuilder<StudentAnswer> builder)
        {
           // builder.HasOne(P => P.StudentExamAttempt).WithMany().HasForeignKey(P => P.AttemptId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(P => P.Question).WithMany().HasForeignKey(P => P.QuestionId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(P => P.SelectedChoice).WithMany().HasForeignKey(P => P.SelectedChoiceId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(P => P.SelectedAnswerOption).WithMany().HasForeignKey(P => P.SelectedAnswerOptionId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
