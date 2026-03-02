using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
  public  class NotificationSpecefication:Specefication<Notification>
    {
        public NotificationSpecefication(string userId):base(P=>P.UserId==userId)
        {
           
        }
    }
}
