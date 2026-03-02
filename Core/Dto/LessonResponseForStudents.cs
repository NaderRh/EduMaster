using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class LessonResponseForStudents
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string CourseTitle { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DurationMinutes { get; set; }
        public LessonType LessonType { get; set; }
        public int? MaxStudents { get; set; }
        public string? MeetingURL { get; set; }
        public string TeacherName { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<LessonMaterialDto> Materials { get; set; }
    }
}
