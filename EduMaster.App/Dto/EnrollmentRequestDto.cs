using System.ComponentModel.DataAnnotations;

namespace EduMaster.App.Dto
{
    public class EnrollmentRequestDto
    {
        [Required]
        public int CourseId { get; set; }
    }
}
