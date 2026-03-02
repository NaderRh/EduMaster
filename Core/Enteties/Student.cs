using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Enteties
{
   public class Student
    {
        public Guid Id { get; set; }

        [Required]
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public  AppUser User { get; set; }

        public int GradeLevelId { get; set; }
        public GradeLevel GradeLevel { get; set; }

        public string? ImagUrl { get; set; }
        public string? ParentInfo { get; set; }

        public string? Phonenumber { get; set; }
    }
}
