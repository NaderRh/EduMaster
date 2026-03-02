using System.ComponentModel.DataAnnotations;
using Core.Enums;
using Microsoft.AspNetCore.Http;

namespace EduMaster.App.Dto
{
    public class CreateLessonDto
    {
         
        public int CourseId { get; set; }

       
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime StartTime { get; set; }
        public int DurationMinutes { get; set; }
        
         public bool IsOnline { get; set; }
       
        public decimal? Price { get; set; }
       
        
      
       
        public string? Location { get; set; }
        
    }
}
