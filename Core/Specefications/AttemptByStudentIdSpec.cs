using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class AttemptByStudentIdSpec:Specefication<ExamAttempt>
    {
        public AttemptByStudentIdSpec(Guid studentId):base(P=>P.StudentId==studentId)
        {
            AddInclude(P => P.Exam);
        }
    }
}
