using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 

namespace Core.Specefications
{
   public class SessionsByUserIdSpec:Specefication<UserSession>
    {
        public SessionsByUserIdSpec(string userId):base(s => s.UserId == userId)
         
        
        {
            AddOrderByDescending(s => s.ExpiresAt);

        }

    }
}
