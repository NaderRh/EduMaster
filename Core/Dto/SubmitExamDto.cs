using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ServiceDto
{
   public class SubmitExamDto
    {
        public int ExamId { get; set; }
        
        public List<StudentAnswerDto> Aanswers { get; set; }

    }
}
