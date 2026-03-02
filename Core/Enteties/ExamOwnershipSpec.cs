using Core.Specefications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enteties
{
   public class ExamOwnershipSpec :Specefication<Exam>
    {
        public ExamOwnershipSpec(int courseId,Guid teacherId):base(P=>P.Id==courseId&&P.TeacherId==teacherId) 
        {
            
        }

    }
}
