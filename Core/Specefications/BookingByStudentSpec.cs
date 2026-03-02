using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class BookingByStudentSpec:Specefication<Booking>
    {
        public BookingByStudentSpec(Guid studentId):base(P=>P.StudentId==studentId)
        {
            AddInclude("Lesson.Course.Teacher.AppUser.FullName");
            AddOrderByDescending(P => P.BookingTime);
        }
    }
}
