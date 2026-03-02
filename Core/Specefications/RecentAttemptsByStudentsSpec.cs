using Core.Enteties;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class RecentAttemptsByStudentsSpec:Specefication<ExamAttempt>
    {
        public RecentAttemptsByStudentsSpec(Guid studentId,int count):base(P=>P.StudentId==studentId&&P.Status==AttemptStatus.Graded)
        {
            AddInclude("Exam");
            AddOrderByDescending(P => P.EndTime);
            ApplyPaging(0, count);
        }
    }
}
