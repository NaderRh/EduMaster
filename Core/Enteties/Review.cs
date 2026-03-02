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
   public class Review
    {
        
        public int Id { get; set; }
         public int CourseId { get; set; }
        public Course Course { get; set; }
        
        public Guid StudentId { get; set; }
        
        public   Student Student { get; set; }
        public Guid TeacherId { get; set; }
        public   TeacherProfile Teacher { get; set; }
        public int? LessonId { get; set; }
        public   Lesson? Lesson { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime ReviewDate { get; set; } = DateTime.UtcNow;
        public ReviewState State { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedByUserId { get; set; }
        public string? ReasonForHiding { get; set; }



}
}
