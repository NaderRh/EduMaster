using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
    public class StudentAndCourseWithtSpecification:Specefication<Enrollment>
    {
        public StudentAndCourseWithtSpecification(Guid studentid, int courseid):base(s=>s.StudentId==studentid&&s.CourseId== courseid)
        {
            
        }
    }
}
