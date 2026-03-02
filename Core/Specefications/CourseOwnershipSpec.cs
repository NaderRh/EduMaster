using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class CourseOwnershipSpec:Specefication<Course>
    {
        public CourseOwnershipSpec(int courseId,Guid teacherId):base(P=>P.Id==courseId&&P.TeacherId==teacherId) 
        {
            
        }
    }
}
