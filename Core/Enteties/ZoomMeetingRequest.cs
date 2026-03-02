using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enteties
{
    public class ZoomMeetingRequest
    {
        public string Code { get; set; }
        public string LessonTitle { get; set; }
        public DateTime StartTime { get; set; }

    }
}
