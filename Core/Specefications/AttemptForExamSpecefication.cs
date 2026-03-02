using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class AttemptForExamSpecefication:Specefication<ExamAttempt>
    {
        public AttemptForExamSpecefication(int examId):base(P => P.ExamId == examId)
        {
            AddInclude("Student.User");
            AddInclude("Exam");
            AddOrderByDescending(P => P.Score);
        }
    }
}
