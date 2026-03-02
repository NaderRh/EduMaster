using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
    public class LessonAndStudentWithSpecification:Specefication<Enrollment>
    {
        public LessonAndStudentWithSpecification(Guid studentId,int lessonId):base(s=>s.StudentId==studentId&&s.lessonId==lessonId)
        {
            
        }

    }
}
