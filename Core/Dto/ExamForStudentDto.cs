using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ServiceDto
{
   public class ExamForStudentDto
    {
        public int ExamId { get; set; }
        public int AttemptId { get;set; }
        public string Title { get; set; }
        public List<QuestionForStudentDto> Question { get; set; }
    }
}
