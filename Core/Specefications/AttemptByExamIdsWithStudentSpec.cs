using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class AttemptByExamIdsWithStudentSpec:Specefication<ExamAttempt>
    {
        public AttemptByExamIdsWithStudentSpec(List<int>examIds):base(P=>examIds.Contains(P.ExamId))
        {
            AddInclude(P => P.Student.User);
        }
    }
}
