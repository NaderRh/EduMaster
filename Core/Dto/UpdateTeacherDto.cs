using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class UpdateTeacherDto
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string? Bio { get; set; }
        public int ExperienceYears { get; set; }
        public string? Specelization { get; set; }
    }
}
