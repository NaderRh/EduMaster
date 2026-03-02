using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class ExamByCourseSpecefication:Specefication<Exam>
    {
        public ExamByCourseSpecefication(int courseId):base(e => e.CourseId == courseId)
        {
            AddInclude("Questions.Options");
            AddInclude("Teacher");
            AddInclude("Course");
        }
    }
}
