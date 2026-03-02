using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
  public  class AllTeacherSpecefication:Specefication<TeacherProfile>
    {
        public AllTeacherSpecefication()
        {
            AddInclude("AppUser");
            
        }
        public AllTeacherSpecefication(Guid teacherId):base(P=>P.Id==teacherId)
        {
            AddInclude("AppUser");

        }
    }
}
