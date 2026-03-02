namespace EduMaster.App.Dto
{
    public class CreatePaymentDto
    {
        public int? LessonId { get; set; }
        public int? CourseId { get; set; }
        public int PaymentMethodId { get; set; }

    }
}
