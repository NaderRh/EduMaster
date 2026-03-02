using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
  public  class CreateTeacherDto
    {
        public string FullName { get; set; }
        [EmailAddress]
        public string Email{ get; set; }
        [Phone]
        public string PhoneNumber { get; set; }
        public string? Bio{ get; set; }
        public int ExperienceYears { get; set; }
        public string? Specelization {  get; set; }

    }
}
