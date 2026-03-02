using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class AllGradeLevelsSpecification:Specefication<GradeLevel>
    {
        public AllGradeLevelsSpecification():base()
        {
            
        }
        public AllGradeLevelsSpecification(int gradeId):base(P=>P.Id==gradeId) 
        {
            
        }
    }
}
