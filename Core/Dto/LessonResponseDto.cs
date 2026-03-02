using Core.Dto;
using Core.Enums;

namespace EduMaster.App.Dto
{
    public class LessonResponseDto
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string CourseTitle { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DurationMinutes { get; set; }
        public LessonType LessonType { get; set; }
        public int? MaxStudents { get; set; }
        public string? StartMeetingUrl { get; set; }
        public string TeacherName { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<LessonMaterialDto> Materials { get; set; }
    }
}
