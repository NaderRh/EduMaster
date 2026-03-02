using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
  public  class MyExamDetailsSpecefication:Specefication<Exam>
    {
        public MyExamDetailsSpecefication(int examId,Guid teacherId)
            : base(e => e.Id == examId&& e.TeacherId==teacherId)
        {
            
            AddInclude("Questions.Options");
            AddInclude( P=>P.Course);
            AddInclude("Teacher.AppUser");
        }
    }
}
