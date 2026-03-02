using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class ExamWithDetailsSpecefication:Specefication<Exam>
    {
        public ExamWithDetailsSpecefication(int examId):base(P => P.Id == examId)
        {
            AddInclude(P => P.Questions);
            AddInclude("Questions.Options");
            AddInclude("Course");
            AddInclude("Teacher");
            
        }
         
    }
}
