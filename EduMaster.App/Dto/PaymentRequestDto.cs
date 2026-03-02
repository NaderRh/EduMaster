namespace EduMaster.App.Dto
{
    public class PaymentRequestDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int? CourseId { get; set; }
        public int? LessonId { get; set; }
        public int PaymentMethodId { get; set; }
    }
}
