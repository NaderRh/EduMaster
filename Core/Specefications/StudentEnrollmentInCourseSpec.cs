using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class StudentEnrollmentInCourseSpec:Specefication<Enrollment>
    {
        public StudentEnrollmentInCourseSpec(int courseId ,Guid studentId):base(P=>P.CourseId==courseId&&P.StudentId==studentId)
        {
            
        }
    }
}
