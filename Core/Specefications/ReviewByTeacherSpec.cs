using Core.Enteties;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Specefications
{
   public class ReviewByTeacherSpec:Specefication<Review>
    {
        public ReviewByTeacherSpec(Guid teacherId,ReviewState state):base(P=>P.TeacherId==teacherId&&P.State==state)
        {
            AddInclude("Student.User");
            AddOrderByDescending(P=>P.ReviewDate);
        }
        public ReviewByTeacherSpec(Guid teacherId ) : base(P => P.TeacherId == teacherId  )
        {
            AddInclude("Student.User");
            AddOrderByDescending(P => P.ReviewDate);
        }
    }
}
