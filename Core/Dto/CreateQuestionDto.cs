using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ServiceDto
{
   public class CreateQuestionDto
    {
        public string Text { get; set; }
        public List<CreateOptionsDto> Options { get; set; }
        public QuestionType QuestionType { get; set; }
       public int Marks { get; set; }
    }
}
