using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
    public class QuestionResponseDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public string QuestionType { get; set; }
        public int Marks { get; set; }
        public List<AnswerOptionResponseDto> Options { get; set; }

    }
}
