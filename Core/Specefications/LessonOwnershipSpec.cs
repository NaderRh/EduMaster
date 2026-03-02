using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class LessonOwnershipSpec:Specefication<Lesson>
    {
        public LessonOwnershipSpec(int lessonId,Guid teacherId):base(P=>P.Id==lessonId&&P.Course.TeacherId==teacherId)
        {
            AddInclude("Course");
            
        }
        public LessonOwnershipSpec(int lessonId, string teacherId) : base(P => P.Id == lessonId && P.Course.Teacher.AppUser.Id == teacherId)
        {
            AddInclude("Course");

        }
        public LessonOwnershipSpec():base()
        {
            
        }
    }
}
