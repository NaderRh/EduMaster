using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class CreateOrUpdateReviewDto
    {
        [Range(1,5)]
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
