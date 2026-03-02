using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class RecentReviewDto
    {
        public int Rating { get; set; }
        public string Comment { get; set; }
        public string StudentName { get; set; }
    }
}
