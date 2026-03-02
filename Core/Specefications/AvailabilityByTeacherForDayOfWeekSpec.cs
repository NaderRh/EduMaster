using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
  public  class AvailabilityByTeacherForDayOfWeekSpec:Specefication<TeacherAvailability>
    {
        public AvailabilityByTeacherForDayOfWeekSpec(Guid teacherId,DayOfWeek day):base(P=>P.TeacherId==teacherId&&P.DayOfWeek==day)
        {
            
        }
    }
}
