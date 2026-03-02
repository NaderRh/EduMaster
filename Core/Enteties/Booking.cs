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
   public class Booking
    {
        public int Id { get; set; }

       
        public Guid StudentId { get; set; }
        public   Student Student { get; set; }

        public Guid TeacherId { get; set; }
        public TeacherProfile TeacherProfile { get; set; }

        public int LessonId { get; set; }
        public virtual Lesson? Lesson { get; set; }

        public DateTime BookingTime { get; set; } = DateTime.UtcNow;

        public BookingStatus Status { get; set; } 
      
        public int? PaymentId { get; set; }
       
        public   Payment? Payment { get; set; }
    }
}
