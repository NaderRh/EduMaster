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
    public class TeacherConfiguration : IEntityTypeConfiguration<TeacherProfile>
    {
        public void Configure(EntityTypeBuilder<TeacherProfile> builder)
        {
           builder.HasOne(P => P.AppUser).WithOne().HasForeignKey<TeacherProfile>(P => P.UserId).OnDelete(DeleteBehavior.Cascade);

        }
    }
}
