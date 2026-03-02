using EduMaster.App.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ServiceDto
{
   public class QuestionForStudentDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public List<AnswerOptionDto> Options { get; set; }

    }
}
