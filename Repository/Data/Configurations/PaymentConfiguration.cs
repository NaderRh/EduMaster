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
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasOne(P => P.Student).WithMany().HasForeignKey(P => P.StudentId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(l=>l.Lesson).WithMany().HasForeignKey(l=>l.LessonId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
