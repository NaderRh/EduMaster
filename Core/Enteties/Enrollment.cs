using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enteties
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int? PymentId { get; set; }
        public Payment? Payment { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public Guid StudentId { get; set; }
        public Student Student { get; set; }
        public Course Course { get; set; }
        public int? CourseId { get; set; }
        public Lesson lesson { get; set; }
        public int? lessonId { get; set; }
        public EnrollmentStatus Status { get; set; }
        public decimal PricePaid { get; set; }

      
        public string? Grade { get; set; }
    }
}
