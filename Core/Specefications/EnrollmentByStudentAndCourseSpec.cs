using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class EnrollmentByStudentAndCourseSpec:Specefication<Enrollment>
    {
        public EnrollmentByStudentAndCourseSpec(Guid studentId,int courseId):base(P=>P.StudentId==studentId&&P.CourseId==courseId)
        {
            
        }
    }
}
