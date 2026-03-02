using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class LessonByCourseIdSpec:Specefication<Lesson>
    {
        public LessonByCourseIdSpec(int courseId):base(P=>P.CourseId==courseId)
        {
            AddInclude("LessonContents");
            AddOrderBy(P=>P.StartTime);
        }
    }
}
