using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class ExamByTeacherSpecefication:Specefication<Exam>
    {
        public ExamByTeacherSpecefication(Guid teacherId): base(P => P.TeacherId == teacherId)
        {
            AddInclude("Course");
            AddInclude("Questions.Options");
        }
        
         
    }
}
