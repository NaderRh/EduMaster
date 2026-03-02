using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class StudentByGradeLevelSpec:Specefication<Student>
    {
        public StudentByGradeLevelSpec(int gradeLevelId):base(P=>P.GradeLevelId==gradeLevelId)
        {
            AddInclude("User");
        }
    }
}
