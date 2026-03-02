using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class EnrollmentsForStudentSpec:Specefication<Enrollment>
    {
        public EnrollmentsForStudentSpec(Guid studentId):base(P=>P.StudentId==studentId)
        {
            AddInclude("Course.Teacher.AppUser");
            
        }
    }
}
