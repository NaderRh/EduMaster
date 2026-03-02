using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
  public  class ExamByIdSpec:Specefication<Exam>
    {
        public ExamByIdSpec(int examId):base(P=>P.Id==examId)
        {
            
        }
    }
}
