namespace EduMaster.App.Dto
{
    public class CourseResponseDto
    {
        public int Id { get; set; }
        public Guid TeacherId { get; set; }
        public string TeacherName { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? CoverImageURL { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
