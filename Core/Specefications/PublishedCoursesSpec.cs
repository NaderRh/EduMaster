using Core.Enteties;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
  public  class PublishedCoursesSpec:Specefication<Course>
    {
        public PublishedCoursesSpec():base(P=>P.Status==CourseStatus.Published)
        {
            AddInclude("Teacher.AppUser");
        }
    }
}
