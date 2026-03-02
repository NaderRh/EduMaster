using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class NextUpComingLessonForStudentSpec:Specefication<Lesson>
    {
        public NextUpComingLessonForStudentSpec(List<int> courseIds)
              : base(lesson => courseIds.Contains(lesson.CourseId) && lesson.StartTime > DateTime.UtcNow)
        {
            AddInclude(lesson => lesson.Course);
            AddOrderBy(lesson => lesson.StartTime); 
        }
    }
}
