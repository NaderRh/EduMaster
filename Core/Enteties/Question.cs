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
    public class Question
    {
        
        public int Id { get; set; }
 
        public int ExamId { get; set; }
        
        public virtual Exam Exam { get; set; }
   
        public string Text { get; set; }
        public ICollection<AnswerOption> Options { get; set; }=new HashSet<AnswerOption>();
         
        public QuestionType QuestionType { get; set; }

        public int Marks { get; set; }
    }
}
