using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class UpdateNameDto
    {
        
        [Required]
        
        public string NewName { get; set; }
    }
}
