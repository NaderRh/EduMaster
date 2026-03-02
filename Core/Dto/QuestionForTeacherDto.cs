using Core.Enteties;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class QuestionForTeacherDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public QuestionType QuestionType { get; set; }
        public int? CorrectAnswerOptionId { get; set; }
        public List<AnswerOption> Options { get; set; }
    }
}
