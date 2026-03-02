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
    public class LessonContentConfiguration : IEntityTypeConfiguration<LessonContent>
    {
        public void Configure(EntityTypeBuilder<LessonContent> builder)
        {
           //builder.HasOne(P => P.Lesson).WithMany().HasForeignKey(P => P.LessonId).OnDelete(DeleteBehavior.Cascade);
            builder.Property(p=>p.ContentType).HasConversion<String>();
        }
    }
}
