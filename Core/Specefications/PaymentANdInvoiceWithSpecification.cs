using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
    public class PaymentANdInvoiceWithSpecification:Specefication<Payment>
    {
        public PaymentANdInvoiceWithSpecification(long? InvoiseId):base(p=>p.InvoiceId==InvoiseId)
        {
            
        }
    }
}
