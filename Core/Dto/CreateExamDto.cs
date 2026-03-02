using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ServiceDto
{
   public class CreateExamDto
    {
        public int? CourseId { get; set; }
        public int GradeLevelId { get; set; }
        public int? LessonId { get; set; }
        public string Title { get; set; }
        public int DurationMinutes { get; set; }
        public string Instructions { get; set; }
        public int TotalMarks { get; set; }
        public DateTime AvailableFrom { get; set; }

        public DateTime AvailableTo => AvailableFrom.AddMinutes(DurationMinutes);


        public List<CreateQuestionDto> Questions{ get; set; } 
    }
}
