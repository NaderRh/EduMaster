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
    public class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
           
           // builder.HasOne(P => P.Exam).WithMany(p=>p.Questions).HasForeignKey(P => P.ExamId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(P => P.Options).WithOne(P=>P.Question).HasForeignKey(P => P.QuestionId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
