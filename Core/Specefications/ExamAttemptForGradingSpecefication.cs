using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class ExamAttemptForGradingSpecefication:Specefication<ExamAttempt>
    {
        public ExamAttemptForGradingSpecefication( int attemptId):base(e => e.Id == attemptId)
        {
            AddInclude(e => e.StudentAnswers);
            AddInclude(e => e.Exam);
            AddInclude(e => e.Exam.Questions);
            AddInclude("Exam.Questions.Options");
            AddInclude("Student.User");

        }
    }
}
