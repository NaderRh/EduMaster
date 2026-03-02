using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
  public  class StudentDashboradDto
    {
        public int ActiveCoursesCount { get; set; }
        public UpComingLessonDto NextUpComingLesson { get; set; }
        public List<RecentExamResultDto> RecentExamResults { get; set; }
    }
}
