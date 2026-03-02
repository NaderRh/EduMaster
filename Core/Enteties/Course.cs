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
    public class Course
    {
        public int Id { get; set; }
        public Guid TeacherId { get; set; }
        public virtual TeacherProfile Teacher { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? CoverImageURL { get; set; }
        public decimal Price { get; set; }
        public int GradeLevelId { get; set; }
        public GradeLevel GradeLevel { get; set; }
       public CourseStatus Status { get; set; }
        

       
        public bool IsCompleted { get; set; }
    }
}
