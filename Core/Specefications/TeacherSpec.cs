using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class TeacherSpec:Specefication<TeacherProfile>
    {
        public TeacherSpec(Guid teacherId):base(P=>P.Id==teacherId)
        {
            
        }
    }
}
