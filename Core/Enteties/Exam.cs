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
  public  class Exam
    {
        public int Id { get; set; }
        public ICollection<Question> Questions { get; set; }=new HashSet<Question>();
        public int? CourseId { get; set; }
        public virtual Course? Course { get; set; }
        public int? LessonId { get; set; }
        public virtual Lesson? Lesson { get; set; }
        public Guid TeacherId { get; set; }    
        public virtual TeacherProfile Teacher { get; set; }
        public string Title { get; set; }
        public string? Instructions { get; set; }
        public int DurationMinutes { get; set; }
        public int GradeLevelId { get; set; }
        public GradeLevel GradeLevel { get; set; }

        public int TotalMarks { get; set; }
        public ExamStatus ExamStatus { get; set; }
        public DateTime AvailableFrom { get; set; }

        public DateTime AvailableTo { get; set; }

        public ICollection<ExamAttempt> Attempts { get; set; } = new HashSet<ExamAttempt>();
    }
}
