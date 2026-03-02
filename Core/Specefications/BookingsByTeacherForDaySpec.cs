using Core.Enteties;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class BookingsByTeacherForDaySpec:Specefication<Booking>
    {
        public BookingsByTeacherForDaySpec(Guid teacherId,DateTime date):base(P=>P.TeacherId==teacherId )
        {
            
        }
    }
}
