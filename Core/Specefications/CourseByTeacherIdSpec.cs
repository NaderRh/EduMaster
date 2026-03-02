using Core.Enteties;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class CourseByTeacherIdSpec:Specefication<Course>
    {
        public CourseByTeacherIdSpec(Guid teacherId):base(P=>P.TeacherId==teacherId&&P.Status!=CourseStatus.Archived)
        {
            AddInclude("Teacher.AppUser");
        }
        public CourseByTeacherIdSpec(int courseId):base(P=>P.Id==courseId)
        {
            AddInclude("Teacher.AppUser");
        }
    }
}
