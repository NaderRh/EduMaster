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
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasOne(P => P.Student).WithMany().HasForeignKey(P => P.StudentId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(P => P.Teacher).WithMany().HasForeignKey(P => P.TeacherId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(P=>P.Course).WithMany().HasForeignKey(P=>P.CourseId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
