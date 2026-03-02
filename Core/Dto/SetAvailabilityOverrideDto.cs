using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class SetAvailabilityOverrideDto
    {
        public DateOnly Date {  get; set; } 

        public List<AvailabilitySlotDto> Slots { get; set; }
    }
}
