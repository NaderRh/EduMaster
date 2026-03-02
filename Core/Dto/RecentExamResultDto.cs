using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class RecentExamResultDto
    {
        public string ExamTitle { get; set; }
        public decimal? Score { get; set; }
        public int TotalMarks { get; set; }
    }
}
