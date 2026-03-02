using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enteties
{
   public class StudentAnswer
    {
         
        public int Id { get; set; }

        public int ExamAttemptId { get; set; }
        public ExamAttempt ExamAttempt { get; set; }
     
        public int SelectedAnswerOptionId { get; set; }
        public AnswerOption SelectedAnswerOption { get; set; }
        public int QuestionId { get; set; }
        
        public virtual Question Question { get; set; }

        public int? SelectedChoiceId { get; set; } //note=> Nullable for non-multiple-choice questions
        
        public virtual Choice? SelectedChoice { get; set; }

        public bool IsCorrect { get; set; }
    }
}
