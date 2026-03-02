using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Enums;

namespace Core.Enteties
{
  public  class LessonContent
    {
        
        public int Id { get; set; }

         
        public int LessonId { get; set; }
        
        public virtual Lesson Lesson { get; set; }

         
        public string Title { get; set; }

        public ContentType ContentType { get; set; }
         
         
        public string FileName { get; set; }
        public string FilePath { get; set; }

    }
}
