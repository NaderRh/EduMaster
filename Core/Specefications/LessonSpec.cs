using Core.Enteties;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class LessonSpec:Specefication<Lesson>
    {
        public LessonSpec(int lessonId):base(P=>P.Id==lessonId)
        {
            AddInclude("Course.Teacher.AppUser");
            AddInclude(P=>P.Materials);
            
        }
        public LessonSpec(LessonStatus status):base(P=>P.Status==status)
        {
            AddInclude("Course.Teacher.AppUser");
            AddInclude(P => P.Materials);
        }
        public LessonSpec( ) : base( )
        {
            AddInclude("Course.Teacher.AppUser");
            AddInclude("Materials");
        }
    }
}
