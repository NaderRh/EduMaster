using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
  public  class UpCommingBookingsForTeacherSpec:Specefication<Booking>
    {
        public UpCommingBookingsForTeacherSpec(Guid teacherId,int count):base(P=>P.TeacherId==teacherId
        )
        {
            AddInclude("Student.User");
            AddOrderBy(P => P.BookingTime);
            ApplyPaging(0, count);
        }
    }
}
