using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Enteties;

namespace Core.Specefications
{
    public class UpcomingScheduleForStudentSpecification : Specefication<Enrollment>
    {
        public UpcomingScheduleForStudentSpecification(List<int> courseIds)
            : base(enrollment => courseIds.Contains(enrollment.CourseId.Value)
                                 && enrollment.lesson.StartTime > DateTime.UtcNow)
        {
            AddInclude(e => e.Course);
            AddInclude(e => e.lesson);
            AddOrderBy(e => e.lesson.StartTime);
        }
    }

}
