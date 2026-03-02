using Core.Enteties;

namespace Core.Specefications
{
    public class CourseWithTeacherSpec : Specefication<Course>
    {
        public CourseWithTeacherSpec()
        {
            AddInclude(c => c.Teacher);
            AddInclude(c => c.Teacher.AppUser);
        }

        public CourseWithTeacherSpec(int id) : base(c => c.Id == id)
        {
            AddInclude(c => c.Teacher);
            AddInclude(c => c.Teacher.AppUser);
        }

        public CourseWithTeacherSpec(Guid teacherId) : base(c => c.TeacherId == teacherId)
        {
            AddInclude(c => c.Teacher);
            AddInclude(c => c.Teacher.AppUser);
        }
    }
}
