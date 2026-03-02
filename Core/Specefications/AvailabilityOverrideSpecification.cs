using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class AvailabilityOverrideSpecification:Specefication<AvailabilityOverride>
    {
        public AvailabilityOverrideSpecification(Guid teacherId,int year,int month ):base(P=>P.TeacherId==teacherId
        &&P.Date.Year==year
        &&P.Date.Month==month)
        {
            AddOrderBy(P => P.Date);
        }
    }
}
