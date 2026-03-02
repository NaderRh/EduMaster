using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class StudentByApplicationUserIdSpecefication:Specefication<Student>
    {
        public StudentByApplicationUserIdSpecefication(string appUserId):base(P=>P.UserId==appUserId)
        {
            AddInclude("AppUser");
            AddInclude("GradeLevel");
        }
    }
}
