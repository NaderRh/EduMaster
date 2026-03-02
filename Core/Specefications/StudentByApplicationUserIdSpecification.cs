using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class StudentByApplicationUserIdSpecification:Specefication<Student>
    {
        public StudentByApplicationUserIdSpecification(string userId):base(P=>P.UserId==userId)
        {
            AddInclude(P => P.User);
        }
    }
}
