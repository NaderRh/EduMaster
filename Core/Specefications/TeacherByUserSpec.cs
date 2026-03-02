using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class TeacherByUserSpec:Specefication<TeacherProfile>
    {
        public TeacherByUserSpec(string userId):base(t => t.UserId == userId)
        {
            
        }
        public TeacherByUserSpec():base()
        {
            
        }
        public TeacherByUserSpec(Guid id):base(t => t.Id == id)
        {
            
        }
    }
}
