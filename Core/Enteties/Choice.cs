using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enteties
{
   public class Choice
    {
        
        public int Id { get; set; }

        
        public int QuestionId { get; set; }
        
        public   Question Question { get; set; }

       
        public string ChoiceText { get; set; }

        public bool IsCorrect { get; set; }
    }
}
