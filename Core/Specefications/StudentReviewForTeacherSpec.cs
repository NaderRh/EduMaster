using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class StudentReviewForTeacherSpec:Specefication<Review>
    {
        public StudentReviewForTeacherSpec(Guid teacherId,Guid studentId):base(P=>P.StudentId==studentId&&P.TeacherId==teacherId)
        {
            
        }
    }
}
