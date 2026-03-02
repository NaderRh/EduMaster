using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class TeacherExamSummaryDto
    {
        public int ExamId { get; set; }
        public string ExamTitle { get; set; }
        public string? CourseTitle { get; set; }

        public int NumberOfAttempts { get; set; }
        public decimal AvgScore { get; set; }
        public List<StudentAttemptsSummaryDto> Attempts { get; set; }

    }
}
