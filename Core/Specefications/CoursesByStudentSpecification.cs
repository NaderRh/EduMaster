using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Enteties;

namespace Core.Specefications
{
    public class CoursesByStudentSpecification : Specefication<Enrollment>
    {
        public CoursesByStudentSpecification(Guid studentId)
           : base(e => e.StudentId == studentId) 
        {
          
            AddInclude(e => e.Course);
            AddInclude(e => e.Course.Teacher); 
        }
    }
}
