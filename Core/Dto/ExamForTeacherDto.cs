using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class ExamForTeacherDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Instructions { get; set; }
        public int DurationInMinuits { get; set; }
        public List<QuestionForTeacherDto> Questions { get; set; }
    }
}
