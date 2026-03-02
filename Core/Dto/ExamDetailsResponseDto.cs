using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class ExamDetailsResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Instructions { get; set; }
        public int DurationMinutes { get; set; }
        public int TotalMarks { get; set; }
        public DateTime AvailableFrom { get; set; }
        public DateTime AvailableTo { get; set; }
        public string CourseName { get; set; } // كائن كامل بدلاً من null
        public string TeacherName { get; set; } // كائن كامل بدلاً من null
        public List<QuestionResponseDto> Questions { get; set; }
    }
}
