using Core.Enteties;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class PublishedLessonsByCourseIdSpec:Specefication<Lesson>
    {
        public PublishedLessonsByCourseIdSpec(int courseId):base(P=>P.CourseId==courseId&&P.Status==LessonStatus.Published) 
        {
            AddInclude(P => P.Course.Teacher.AppUser);
            AddOrderBy(P => P.StartTime);
        }
    }
}
