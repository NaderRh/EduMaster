using Core.Enteties;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Data.Configurations
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {

            
            builder.HasOne(u => u.Student)
                   .WithOne(s => s.User)  
                   .HasForeignKey<Student>(s => s.UserId)  
                   .OnDelete(DeleteBehavior.Restrict);  

        
            builder.HasOne(u => u.TeacherProfile)
                   .WithOne(s => s.AppUser)  
                   .HasForeignKey<TeacherProfile>(s => s.UserId)  
                   .OnDelete(DeleteBehavior.Restrict);  

        }
    }
}
