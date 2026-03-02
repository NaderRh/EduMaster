using Core.Enteties;
using Core.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
   public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLogin { get; set; }
        public UserRole Role { get; set; }
        public Guid StudentId { get; set; }
        public Student? Student { get; set; }
        public Guid TeacherId { get; set; }
        public TeacherProfile? TeacherProfile { get; set; }


    }
}
