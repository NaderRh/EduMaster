using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class MaterialByLessonIdSpec :Specefication<LessonContent>
    {
        public MaterialByLessonIdSpec(int lessonId):base(P=>P.LessonId==lessonId)
        {
            
        }
    }
}
