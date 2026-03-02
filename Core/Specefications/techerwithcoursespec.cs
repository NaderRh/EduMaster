using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Enteties;

namespace Core.Specefications
{
    public class techerwithcoursespec:Specefication<TeacherProfile>

    {
     

        public techerwithcoursespec(Guid teacherId) : base(t => t.Id == teacherId)
        {
            AddInclude(t => t.course);
            AddInclude(t => t.AppUser);
        }


       public techerwithcoursespec(string userId) : base(t => t.UserId == userId)
        {
            AddInclude(t => t.course);
            AddInclude(t => t.AppUser);
        }

        public techerwithcoursespec()
        {
            AddInclude(t => t.course);
            AddInclude(t => t.AppUser);
        }

        public techerwithcoursespec(int pageSize, int pageIndex)
        {
            AddInclude(t => t.course);
            AddInclude(t => t.AppUser);
            ApplyPaging(pageSize * (pageIndex - 1), pageSize);
        }

        public techerwithcoursespec(string? specelization, int pageSize, int pageIndex)
            : base(t => string.IsNullOrEmpty(specelization) || t.Specelization == specelization)
        {
            AddInclude(t => t.course);
            AddInclude(t => t.AppUser);
            ApplyPaging(pageSize * (pageIndex - 1), pageSize);
        }


       







    }
}
