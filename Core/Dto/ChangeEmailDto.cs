using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class ChangeEmailDto
    {
        [Required]
        public string OtpCode { get; set; }
        [Required]
        [EmailAddress]
        public string NewEmail { get; set; }
    }
}
