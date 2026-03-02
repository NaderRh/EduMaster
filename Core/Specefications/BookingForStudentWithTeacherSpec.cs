using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class BookingForStudentWithTeacherSpec:Specefication<Booking>
    {
        public BookingForStudentWithTeacherSpec(Guid teacherId,Guid studentId):base(P=>P.StudentId==studentId&&P.Lesson.Course.TeacherId==teacherId)
        {
            
        }
    }
}
