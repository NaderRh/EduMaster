using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enteties
{
   public class StudentExamAttemp
    {
         
        public int Id { get; set; }

       
        public Guid StudentId { get; set; }
        
        public Student Student { get; set; }

        
        public int ExamId { get; set; }
        
        public Exam Exam { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int? FinalScore { get; set; }
    }
}
