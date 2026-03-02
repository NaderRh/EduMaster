using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
  public  class LessonResponse
    {
        public int Id { get; set; }

        public int CourseId { get; set; }
        public string CourseTitle { get; set; }


        public string Title { get; set; }


        public string? Description { get; set; }


        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public LessonStatus Status { get; set; }

        public int DurationMinutes { get; set; }
        public bool IsOnline { get; set; }
        public string? Location { get; set; }

        public List<LessonContentDto> Materials { get; set; }
    }
}
