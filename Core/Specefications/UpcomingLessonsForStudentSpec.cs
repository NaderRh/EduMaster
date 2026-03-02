using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
  public  class UpcomingLessonsForStudentSpec:Specefication<Lesson>
    {
        public UpcomingLessonsForStudentSpec(List<int> courseIds):base(l => courseIds.Contains(l.CourseId) && l.StartTime > DateTime.UtcNow)
        {
            AddInclude(l => l.Course);
            AddOrderBy(l => l.StartTime);
            
        }
    }
}
