using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class StudentAttemptDto
    {
        public Guid StudentId { get; set; }
        public string StudentName { get; set; }
        public decimal Score { get; set; }
        public DateTime SubmittedAt { get; set; }

    }
}
