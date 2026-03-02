using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class CourseWithDetailsSpec:Specefication<Course>
    {
        public CourseWithDetailsSpec(int courseId):base(P=>P.Id==courseId)
        {
            AddInclude("Teacher.AppUser");
            
        }
    }
}
