using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Data.Configrations
{
    public class UserSessionsConfiguration : IEntityTypeConfiguration<UserSession>
    {
        public void Configure(EntityTypeBuilder<UserSession> builder)
        {
            builder.HasKey(s => s.Id);

            
            builder.HasOne(s => s.User)
                   .WithMany()
                   .HasForeignKey(s => s.UserId)
                   .IsRequired(); 

           
            builder.Property(s => s.RefreshTokenHash)
                   .IsRequired()
                   .HasMaxLength(256);  

            builder.Property(s => s.DeviceType)
                   .HasMaxLength(256);  

            builder.Property(s => s.IpAddress)
                   .HasMaxLength(45);  
        }
    }
}
