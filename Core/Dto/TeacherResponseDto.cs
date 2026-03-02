using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
  public  class TeacherResponseDto
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }    
        public bool IsVarified { get; set; }
        public string FullName { get; set; }
        public decimal Rating {  get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? Bio { get; set; }
        public int ExperienceYears { get; set; }
        public string? Specelization { get; set; }
    }
}
