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
   public class Lesson
    {
        
        public int Id { get; set; }

       
        public int CourseId { get; set; }
       
        public virtual Course Course { get; set; }

       public LessonStatus Status { get; set; }
        public string Title { get; set; }

        public string? Description { get; set; }

        public DateTime StartTime { get; set; }

        public int DurationMinutes { get; set; }

        public LessonType LessonType { get; set; }

        public int? MaxStudents { get; set; }

        public string? MeetingURL { get; set; }
        public string? StartMeetingURL { get; set; }
        public bool IsOnline { get; set; }
        public string? Location { get; set; }
        public decimal? Price { get; set; }
        public string? RecordingUrl { get; set; }
        public ICollection<LessonContent> Materials { get; set; }=new HashSet<LessonContent>();

    }
}
