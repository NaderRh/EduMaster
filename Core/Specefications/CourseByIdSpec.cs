using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class CourseByIdSpec:Specefication<Course>
    {
        public CourseByIdSpec(int courseId) : base(P=>P.Id==courseId)
        {
            
        }
    }
}
