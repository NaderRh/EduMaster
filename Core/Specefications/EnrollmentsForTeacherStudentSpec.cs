using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class EnrollmentsForTeacherStudentSpec:Specefication<Enrollment>
    {
        public EnrollmentsForTeacherStudentSpec(Guid teacherId):base(P=>P.Course.TeacherId==teacherId)
        {
            AddInclude(P => P.Student.User);
            
        }
    }
}
