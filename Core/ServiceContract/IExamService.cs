using Core.Dto;
using Core.Enteties;
using Services.ServiceDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.ServiceContract
{
   public interface IExamService
    {
        Task<Exam> CreateExamAsync(CreateExamDto createExamDto,Guid teacherId);
        Task<IEnumerable<Exam>> GetExamsByCourseAsync(int courseId);
        Task<Exam> GetExamDetailsAsync(int examId);
        Task<bool> DeleteExamAsync(int examId, Guid teacherId);

        // --- عمليات الطالب ---
        Task<int> StartExamAttemptAsync(int attemptId, Guid studentId );
        Task<ExamResultDto> SubmitExamAttemptAsync(int attemptId, Guid studentId,SubmitExamDto submitExamDto);
        Task<ExamResultDto> GetMyExamResultAsync(int examId, Guid studentId);

        // --- العمليات المتقدمة للمدرس ---
        Task<bool> ToggleExamStatusAsync(int examId, Guid teacherId);
        Task<IEnumerable<StudentAttemptDto>> GetExamAttemptsAsync(int examId, Guid teacherId);
        Task<Exam> DuplicateExamAsync(int examId, Guid teacherId);
        Task<IEnumerable<ExamDetailsResponseDto>> GetMyExamsAsync(Guid teacherId);
        Task<ExamDetailsResponseDto> GetMyExamDetailsAsync(int examId, Guid teacherId);
    }
}
