using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class BookingOwnerShipSpec:Specefication<Booking>
    {
        public BookingOwnerShipSpec(int bookingId,Guid userId):base(P=>P.Id==bookingId&&(P.StudentId==userId||P.TeacherId==userId))
        {
            
        }
    }
}
