using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Enteties;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Core.Specefications
{
    public class ExamWithQuestionsForStudentSpec : Specefication<Exam>
    {
        public ExamWithQuestionsForStudentSpec(int examId)
            : base(e => e.Id == examId /*&& e.AvailableFrom <= DateTime.Now && e.AvailableTo >= DateTime.Now*/)
        {
            AddInclude(e => e.Questions);
            AddInclude("Questions.Options");
        }
    }
}
