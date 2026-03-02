using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ServiceDto
{
   public class ExamResultDto
    {
        
        public string ExamTitle { get; set; }
        public decimal Score { get; set; }
        public int TotalMarkss { get; set; }
        public DateTime SubmittedAt { get; set; }
         
    }
}
