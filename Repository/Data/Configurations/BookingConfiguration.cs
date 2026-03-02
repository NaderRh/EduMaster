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
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.HasOne(P => P.Student).WithMany().HasForeignKey(P => P.StudentId).OnDelete(DeleteBehavior.Restrict);
             
            builder.HasOne(P => P.Lesson).WithMany().HasForeignKey(P => P.LessonId).OnDelete(DeleteBehavior.Restrict);
            builder.Property(p=>p.Status).HasConversion<string>();
        }
    }
}
