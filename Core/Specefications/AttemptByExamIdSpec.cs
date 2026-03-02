using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class AttemptByExamIdSpec:Specefication<ExamAttempt>
    {
        public AttemptByExamIdSpec(int examId):base(a => a.ExamId == examId)
        {
            AddInclude(P => P.Student.User);
            AddInclude(P => P.Exam);
        }
    }
}
