using Core.Enteties;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
  public  class ArchivedCourseByTeacherSpec:Specefication<Course>
    {
        public ArchivedCourseByTeacherSpec(Guid teacherId):base(P=>P.TeacherId==teacherId&&P.Status==CourseStatus.Archived)
        {
            
        }
    }
}
