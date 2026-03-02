using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CoverImageURL { get; set; }
        public decimal Price { get; set; }
        public int GradeLevelId { get; set; }
        public Guid TeacherId { get; set; }
        public string TeacherName { get; set; }
    }
}
