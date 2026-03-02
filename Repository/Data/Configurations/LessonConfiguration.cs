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
    public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
    {
        public void Configure(EntityTypeBuilder<Lesson> builder)
        {
            builder.HasOne(P => P.Course).WithMany().HasForeignKey(P => P.CourseId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(P=>P.Materials).WithOne(P=>P.Lesson).HasForeignKey(P=>P.LessonId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
