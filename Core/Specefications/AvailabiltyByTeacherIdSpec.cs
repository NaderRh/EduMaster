using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class AvailabiltyByTeacherIdSpec:Specefication<TeacherAvailability>
    {
        public AvailabiltyByTeacherIdSpec(Guid teacherId):base(P=>P.TeacherId==teacherId)
        {
            
        }
    }
}
