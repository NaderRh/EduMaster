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
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasOne(P => P.Student).WithMany().HasForeignKey(P => P.StudentId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(P => P.Course).WithMany().HasForeignKey(P => P.CourseId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(P => P.Payment).WithOne(P => P.Enrollment).HasForeignKey<Enrollment>(P => P.PymentId);
        }
    }
}
