using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class ExamByTeacherWithAttemptSpec:Specefication<Exam>
    {
        public ExamByTeacherWithAttemptSpec(Guid teacherId):base(P=>P.TeacherId==teacherId)
        {
             AddInclude(P=>P.Attempts);
            AddInclude(P => P.Course);
            AddInclude("Attempts.Student.User");
            AddOrderBy(P => P.Id);
        }
        public ExamByTeacherWithAttemptSpec(Guid teacherId, int examId) : base(P => P.TeacherId == teacherId && P.Id == examId)
        {
            AddInclude(P => P.Attempts);
            AddInclude(P => P.Course);
            AddInclude("Attempts.Student.User");
            AddOrderBy(P => P.Id);
        }
    }
}
