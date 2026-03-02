using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class ExamOwnershipSpecefication:Specefication<Exam>
    {
        public ExamOwnershipSpecefication(int examId, Guid teacherId)
            : base(P => P.Id == examId && P.TeacherId == teacherId)
        {

        }
        public ExamOwnershipSpecefication(int examId, string teacherId)
           : base(P => P.Id == examId && P.Teacher.AppUser.Id == teacherId)
        {

        }
    }
}
