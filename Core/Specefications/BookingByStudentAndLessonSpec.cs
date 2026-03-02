using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class BookingByStudentAndLessonSpec:Specefication<Booking>
    {
        public BookingByStudentAndLessonSpec(Guid studentId,int lessonId):base(P=>P.StudentId==P.StudentId&&P.Id==lessonId)
        {
            
        }
    }
}
