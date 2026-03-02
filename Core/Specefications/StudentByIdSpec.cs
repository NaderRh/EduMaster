using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
  public  class StudentByIdSpec:Specefication<Student>
    {
        public StudentByIdSpec(Guid id): base(s => s.Id == id)
        {
            
        }
        public StudentByIdSpec(string id) : base(s => s.User.Id == id)
        {

        }
    }
}
