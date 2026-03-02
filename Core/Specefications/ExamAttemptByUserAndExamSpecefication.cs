using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class ExamAttemptByUserAndExamSpecefication:Specefication<ExamAttempt>
    {
        public ExamAttemptByUserAndExamSpecefication(int examId, Guid studentId)
            : base(P => P.ExamId == examId && P.StudentId == studentId)
        {
            AddInclude("Student");
            AddInclude("Exam");
        }
        public ExamAttemptByUserAndExamSpecefication(int examId, string studentId)
           : base(P => P.ExamId == examId && P.Student.User.Id == studentId)
        {
            AddInclude("Student");
            AddInclude("Exam");
        }


    }
}
