using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class BookingResponseDto
    {
         public int Id { get; set; }
        public string CourseTitle { get; set; }
        public string LessonTitle { get; set; }
        public DateTime LessonStartTime { get; set; }
        public string TeacherName { get; set; }
        public DateTime BookingTime { get; set; }
        public string BookingStatus { get; set; }
    }
}
