using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class StudentExamResultDto
    {
        public int AttemptId { get; set; }
        public Guid StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public decimal? Score { get; set; }
        public int TotalMarks { get; set; }
        public DateTime SubmittedAt { get; set; }
        public string Status { get; set; }
            
    }
}
