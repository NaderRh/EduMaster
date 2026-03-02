using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Enteties;

namespace Core.Specefications
{
    public class ExamAttemptWithDetailsSpec:Specefication<ExamAttempt>

    {
        public ExamAttemptWithDetailsSpec(int attemptId, Guid studentId)
            : base(e => e.Id == attemptId && e.StudentId == studentId)
        {
            AddInclude(e => e.StudentAnswers);
            AddInclude(e => e.Exam);
            AddInclude(e => e.Exam.Questions);
            AddInclude("Exam.Questions.Options");
        }
        public ExamAttemptWithDetailsSpec(int attemptId)
            : base(e => e.Id == attemptId)
        {
            AddInclude(e => e.Exam);
            AddInclude("Exam.Questions.Options");
            AddInclude(e => e.StudentAnswers);
            AddInclude("Student.User");
        }
    }
}
