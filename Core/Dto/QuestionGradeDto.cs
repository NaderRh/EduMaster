using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class QuestionGradeDto
    {
        public int QuestionId { get; set; }
        public decimal Score { get; set; }
        public string? Feedback { get; set; }
    }
}
