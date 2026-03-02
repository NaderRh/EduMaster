using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class MaterialWithCourseSpec:Specefication<LessonContent>
    {
        public MaterialWithCourseSpec(int materialId):base(P=>P.Id==materialId)
        {
            AddInclude("Lesson.Course");
        }
    }
}
