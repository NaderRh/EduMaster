using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enteties
{
   public class TeacherProfile
    {
        public Guid Id { get; set; }
       public bool IsVerified { get; set; }
        public string? Bio { get; set; }
        public int ExperienceYears { get; set; }
        public decimal Rating { get; set; }
        public string? Specelization { get; set; }
 
        public string UserId { get; set; }
        public AppUser AppUser { get; set; }

        public string? ZoomAccessToken { get; set; }
        public string? ZoomRefreshToken { get; set; }
        public DateTime? ZoomTokenExpiryDate { get; set; }

        public ICollection<Course> course { get; set; }= new List<Course>();

        public int DefaultSlotDurationMinuits { get; set; }

    }
}
