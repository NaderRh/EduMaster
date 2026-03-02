using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class BookingByTeacherSpec:Specefication<Booking>
    {
        public BookingByTeacherSpec(Guid teacherId,DateTime startDate,DateTime endDate):base(P=>P.TeacherId==teacherId)
        {
            AddInclude("Student");
            AddOrderBy(P=>P.BookingTime);
        }
    }
}
