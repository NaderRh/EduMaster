using Core.Enteties;

namespace Core.Specefications
{
    public class LessonWithCourseSpec : Specefication<Lesson>
    {
        public LessonWithCourseSpec()
        {
            AddInclude(l => l.Course);
            AddInclude(l => l.Course.Teacher);
            AddInclude(l => l.Course.Teacher.AppUser);
        }

        public LessonWithCourseSpec(int id) : base(l => l.Id == id)
        {
            AddInclude(l => l.Course);
            AddInclude(l => l.Course.Teacher);
            AddInclude(l => l.Course.Teacher.AppUser);
        }

        public LessonWithCourseSpec(int courseId, bool byCourseId) : base(l => l.CourseId == courseId)
        {
            AddInclude(l => l.Course);
            AddInclude(l => l.Course.Teacher);
            AddInclude(l => l.Course.Teacher.AppUser);
        }

        public LessonWithCourseSpec(int courseId, DateTime startDate, DateTime endDate) 
            : base(l => l.CourseId == courseId && l.StartTime >= startDate && l.StartTime <= endDate)
        {
            AddInclude(l => l.Course);
            AddInclude(l => l.Course.Teacher);
            AddInclude(l => l.Course.Teacher.AppUser);
        }
    }
}
