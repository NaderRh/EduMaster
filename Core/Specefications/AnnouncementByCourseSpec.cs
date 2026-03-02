using Core.Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
  public  class AnnouncementByCourseSpec:Specefication<Announcement>
    {
        public AnnouncementByCourseSpec(int courseId):base(P=>P.CourseId==courseId)
        {
            AddInclude("Course.Teacher.AppUser");
            AddOrderByDescending(P=>P.CreatedAt);
        }
    }
}
