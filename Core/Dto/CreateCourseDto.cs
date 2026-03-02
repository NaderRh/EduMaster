using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class CreateCourseDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string CoverImageURL { get;set; }
        public decimal Price { get; set; }
        public int GadeLvelId { get; set; }

    }
}
