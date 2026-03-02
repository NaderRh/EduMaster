using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class EnrollmentsForStudentWithCourseSpec:Specefication<Enrollment>
    {
        public EnrollmentsForStudentWithCourseSpec(Guid studentId):base(P=>P.StudentId==studentId)
        {
            AddInclude(P=>P.Course);
            AddInclude(P=>P.Course.Teacher.AppUser);
        }
    }
}
