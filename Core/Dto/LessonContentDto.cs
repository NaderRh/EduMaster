using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class LessonContentDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public ContentType ContentType { get; set; }
        public string ContentUrl { get; set; }
    }
}
