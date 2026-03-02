using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Entities;
using Core.Enums;
using Core.Repository;
using Core.ServiceContract;
using Core.Specefications;
using Services.ServiceDto;




namespace Services
{
    public class ExamService : IExamService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ExamService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Exam> CreateExamAsync(CreateExamDto createExamDto,Guid teacherId)
        {
            var exam = _mapper.Map<Exam>(createExamDto);
            exam.TeacherId=teacherId;
            exam.ExamStatus=ExamStatus.Draft;
            await _unitOfWork.Repository<Exam>().AddAsync(exam);
            await _unitOfWork.Complete();
            return exam;
        }

        public async Task<IEnumerable<Exam>> GetExamsByCourseAsync(int courseId)
        {
            var spec = new  ExamByCourseSpecefication(courseId);
            return await _unitOfWork.Repository<Exam>().GetAllWithSpecAsync(spec);
        }

        public async Task<Exam> GetExamDetailsAsync(int examId)
        {
            var spec = new ExamWithDetailsSpecefication(examId);
            return await _unitOfWork.Repository<Exam>().FristOrDefaultAsync(spec);
        }

        public async Task<bool> DeleteExamAsync(int examId, Guid teacherId)
        {
            var spec = new  ExamOwnershipSpecefication(examId, teacherId);
            var exam = await _unitOfWork.Repository<Exam>().FristOrDefaultAsync(spec);

            if (exam == null) return false;

            _unitOfWork.Repository<Exam>().Delete(exam);
            await _unitOfWork.Complete();
            return true;
        }

        public async Task<int> StartExamAttemptAsync(int examId, Guid studentId)
        {
            var Spec=new ExamByIdSpec(examId);
            var exam = await _unitOfWork.Repository<Exam>().GetByIdWithSpecAsync(Spec);
            if (exam == null) throw new Exception("Exam not found.");

            if (exam.ExamStatus != ExamStatus.Published)
            {
                throw new Exception($"This Is Exam {exam.Title} Not Published Yet ");
            }
             

            var currentTime = DateTime.UtcNow;
            if (currentTime < exam.AvailableFrom) throw new Exception($"عذراً، هذا الامتحان لم يبدأ بعد. سيبدأ في: {exam.AvailableFrom.ToLocalTime()}");
            if (currentTime > exam.AvailableTo.AddMinutes(exam.DurationMinutes)) throw new Exception("عذراً، لقد انتهى وقت هذا الامتحان.");

            var spec = new  ExamAttemptByUserAndExamSpecefication(examId, studentId);
            if (await _unitOfWork.Repository<ExamAttempt>().FristOrDefaultAsync(spec) != null)
            {
                throw new Exception("لقد بدأت هذا الامتحان بالفعل.");
            }

            var attempt = new ExamAttempt
            {
                ExamId = examId,
                StudentId = studentId,
                StartTime = currentTime,
                Status = AttemptStatus.InProgress
            };

            await _unitOfWork.Repository<ExamAttempt>().AddAsync(attempt);
            await _unitOfWork.Complete();
            return attempt.Id;
        }

        public async Task<ExamResultDto> SubmitExamAttemptAsync(int attemptId, Guid studentId,SubmitExamDto submitExamDto)
        {
            var spec = new  ExamAttemptForGradingSpecefication(attemptId);
            var attempt = await _unitOfWork.Repository<ExamAttempt>().GetByIdWithSpecAsync(spec);
            var StuSpec=new StudentByIdSpec(studentId.ToString());
            var student = await _unitOfWork.Repository<Student>().GetByIdWithSpecAsync(StuSpec);
            if (attempt == null || attempt.StudentId != student.Id)
                throw new Exception("Attempt not found or you don't have permission.");
            if (attempt == null || attempt.Status ==  AttemptStatus.Sbmitted) throw new Exception("Invalid attempt or already submitted.");

            attempt.EndTime = DateTime.UtcNow;
            decimal totalScore = 0;

            foreach (var studentAnswerDto in submitExamDto.Aanswers)
            {
                var question = attempt.Exam.Questions.First(q => q.Id == studentAnswerDto.QuestionId);
                var correctOption = question.Options.First(o => o.isCorrect);
                bool isCorrect = correctOption.Id == studentAnswerDto.SelectedOptionId;
                var studentAnswer = new StudentAnswer
                {
                    ExamAttemptId = attempt.Id,
                    QuestionId = studentAnswerDto.QuestionId,
                    SelectedAnswerOptionId = studentAnswerDto.SelectedOptionId,
                    IsCorrect = isCorrect
                };
                await _unitOfWork.Repository<StudentAnswer>().AddAsync(studentAnswer);

                if (isCorrect) totalScore += question.Marks;
            }

            attempt.Score = totalScore;
            
            attempt.Status = AttemptStatus.Sbmitted;

            _unitOfWork.Repository<ExamAttempt>().Update(attempt);
            await _unitOfWork.Complete();

            return _mapper.Map<ExamResultDto>(attempt);
        }

        public async Task<ExamResultDto> GetMyExamResultAsync(int examId, Guid studentId)
        {
            var spec = new  ExamAttemptByUserAndExamSpecefication(examId, studentId.ToString());
            var attempt = await _unitOfWork.Repository<ExamAttempt>().FristOrDefaultAsync(spec);
            return _mapper.Map<ExamResultDto>(attempt);
        }

        public async Task<bool> ToggleExamStatusAsync(int examId, Guid teacherId)
        {
            var spec = new  ExamOwnershipSpecefication(examId, teacherId);
            var exam = await _unitOfWork.Repository<Exam>().FristOrDefaultAsync(spec);

            if (exam == null) return false;

           
            _unitOfWork.Repository<Exam>().Update(exam);
            await _unitOfWork.Complete();
            return true;
        }

        public async Task<IEnumerable<StudentAttemptDto>> GetExamAttemptsAsync(int examId, Guid teacherId)
        {
            var ownershipSpec = new  ExamOwnershipSpecefication(examId, teacherId );
            if (await _unitOfWork.Repository<Exam>().GetByIdWithSpecAsync(ownershipSpec) == null)
            {
                throw new Exception("Exam not found or you don't have permission.");
            }

            var attemptsSpec = new  AttemptForExamSpecefication(examId);
            var attempts = await _unitOfWork.Repository<ExamAttempt>().GetAllWithSpecAsync(attemptsSpec);

            return _mapper.Map<IEnumerable<StudentAttemptDto>>(attempts);
        }

        public async Task<Exam> DuplicateExamAsync(int examId, Guid teacherId)
        {
            var spec = new  ExamWithDetailsSpecefication(examId);
            var originalExam = await _unitOfWork.Repository<Exam>().FristOrDefaultAsync(spec);

            if (originalExam == null || originalExam.TeacherId != teacherId)
            {
                throw new Exception("Exam not found or you don't have permission.");
            }

            var newExam = new Exam
            {
                Title = originalExam.Title + " (نسخة)",
                Instructions = originalExam.Instructions,
                DurationMinutes = originalExam.DurationMinutes,
                TotalMarks = originalExam.TotalMarks,
                CourseId = originalExam.CourseId,
                TeacherId = originalExam.TeacherId,
                 
                Questions = new List<Question>()
            };

            foreach (var q in originalExam.Questions)
            {
                var newQuestion = new Question { Text = q.Text, Marks = q.Marks, QuestionType = q.QuestionType, Options = new List<AnswerOption>() };
                foreach (var o in q.Options)
                {
                    newQuestion.Options.Add(new AnswerOption { Text = o.Text, isCorrect = o.isCorrect });
                }
                newExam.Questions.Add(newQuestion);
            }

            await _unitOfWork.Repository<Exam>().AddAsync(newExam);
            await _unitOfWork.Complete();
            return newExam;
        }
        public async Task<IEnumerable<ExamDetailsResponseDto>> GetMyExamsAsync(Guid teacherId)
        {
            var spec = new  ExamByTeacherSpecefication(teacherId);
            var exams = await _unitOfWork.Repository<Exam>().GetAllWithSpecAsync(spec);

            
            return _mapper.Map<IEnumerable<ExamDetailsResponseDto>>(exams);
        }

        public async Task<ExamDetailsResponseDto> GetMyExamDetailsAsync(int examId, Guid teacherId)
        {
            var spec = new  MyExamDetailsSpecefication(examId, teacherId);
            var exam = await _unitOfWork.Repository<Exam>().FristOrDefaultAsync(spec);

            
            if (exam == null)
            {
                return null;
            }

            return _mapper.Map<ExamDetailsResponseDto>(exam);
        }
    }
}