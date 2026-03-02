using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.ServiceDto
{
   public class CreateOrderDto
    {
        /// <summary>
        /// Shopping cart identifier
        /// </summary>
        [Required]
        public string CartId { get; set; }

        /// <summary>
        /// Payment method ID from Fawaterak
        /// </summary>
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Payment method ID must be a positive integer")]
        public int PaymentMethodId { get; set; }
    }
}
