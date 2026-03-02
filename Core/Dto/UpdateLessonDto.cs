using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class UpdateLessonDto
    {
        


        public string Title { get; set; }


        public string? Description { get; set; }


        public DateTime StartTime { get; set; }

        public int DurationMinutes { get; set; }
        public bool IsOnline { get; set; }
        public string? Location { get; set; }
       
    }
}
