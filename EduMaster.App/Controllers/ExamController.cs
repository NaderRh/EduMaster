using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Core.ServiceContract;
using Services.ServiceDto;
using Core.Specefications;
using Core.Repository;
using Core.Enteties;
using Core.Dto;
using AutoMapper;
using Core.Enums;

[Route("api/[controller]")]
[ApiController]
[Authorize] 
public class ExamsController : ControllerBase
{
    private readonly IExamService _examService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ExamsController(IExamService examService,IUnitOfWork unitOfWork,IMapper mapper)
    {
        _examService = examService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // POST: api/exams
    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> CreateExam([FromBody] CreateExamDto createExamDto)
    {
        var teacherIdString = User.FindFirstValue( "TeacherId");
        if (string.IsNullOrEmpty(teacherIdString))
            return Unauthorized("Teacher ID not found in token");
        var teacherId = Guid.Parse(teacherIdString);

        var exam = await _examService.CreateExamAsync(createExamDto, teacherId);
        return CreatedAtAction(nameof(GetExam), new { examId = exam.Id }, exam);
    }

    // GET: api/courses/{courseId}/exams
    [HttpGet("/api/courses/{courseId}/exams")]
    public async Task<IActionResult> GetExamsByCourse(int courseId)
    {
        var exams = await _examService.GetExamsByCourseAsync(courseId);
        return Ok(exams);
    }

    // GET: api/exams/{examId}
    [HttpGet("{examId}")]
    public async Task<IActionResult> GetExam(int examId)
    {
        var exam = await _examService.GetExamDetailsAsync(examId);
        if (exam == null) return NotFound();
        if (exam.CourseId != null)
        {
            var examrespnse = _mapper.Map<ExamDetailsResponseDto>(exam);
            return Ok(examrespnse);
        }
        else if(exam.LessonId!=null) 
        {
            var examrespnse = _mapper.Map<ExamResponseForLessonDto>(exam);
            return Ok(examrespnse);
        }
        else
        {
            return BadRequest("Lesson or Course are Required");
        }
         
    }

    // DELETE: api/exams/{examId}
    [HttpDelete("{examId}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> DeleteExam(int examId)
    {
        var teacherIdstring = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (teacherIdstring == null) return NotFound($"Teacher With {teacherIdstring} not Found");
        var teacher = new TeacherByAppUserIdSpecification(teacherIdstring);
        var teacherId = await _unitOfWork.Repository<TeacherProfile>().GetByIdWithSpecAsync(teacher);
        var result = await _examService.DeleteExamAsync(examId, teacherId.Id);
        if (!result) return Forbid();
        return NoContent();
    }

    // --- Student Endpoints ---

    // POST: api/exams/{examId}/attempts/start
    [HttpPost("{examId}/attempts/start")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> StartAttempt(int examId)
    {
        var studentIdString = User.FindFirstValue("StudentId");
        if(string.IsNullOrEmpty(studentIdString))
            return Unauthorized("Student ID not found in token");
        var studentId = Guid.Parse(studentIdString);
        var studentSpec=new StudentByIdSpec(studentId);
        var student=await _unitOfWork.Repository<Student>().GetByIdWithSpecAsync(studentSpec);
        if(student == null) return NotFound("Student Not Found");
        var examSpec=new ExamByIdSpec(examId);
        var exam = await _unitOfWork.Repository<Exam>().GetByIdWithSpecAsync(examSpec);
        if (exam == null) return NotFound("Exam not found");
        if (student.GradeLevelId != exam.GradeLevelId)
        {
            return Forbid("You are not allowed to attempt this Exam , it is not your Grade level");
        }
        var attemptId = await _examService.StartExamAttemptAsync(examId, studentId);
        return Ok(new { attemptId });
    }

    // POST: api/exams/attempts/{attemptId}/submit
    [HttpPost("attempts/{attemptId}/submit")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> SubmitAttempt(int attemptId, [FromBody] SubmitExamDto submitDto)
    {
        var studentIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(studentIdString))
            return Unauthorized("Student ID not found in token");
        var studentId = Guid.Parse(studentIdString);
        var result = await _examService.SubmitExamAttemptAsync(attemptId,studentId,submitDto);
        return Ok(result);
    }

    // GET: api/exams/{examId}/my-result
    [HttpGet("{examId}/my-result")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetMyResult(int examId)
    {
        var studentIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(studentIdString))
            return Unauthorized("Student ID not found in token");
        var studentId = Guid.Parse(studentIdString);
        var result = await _examService.GetMyExamResultAsync(examId, studentId);
        if (result == null) return NotFound("No result found for this exam.");
        return Ok(result);
    }

     

    // PATCH: api/exams/{examId}/toggle-status
    [HttpPatch("{examId}/toggle-status")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> ToggleStatus(int examId)
    {
        var teacherIdString = User.FindFirstValue("TeacherId");
        if (string.IsNullOrEmpty(teacherIdString))
            return Unauthorized("Teacher ID not found in token");
        var teacherId = Guid.Parse(teacherIdString);
        var result = await _examService.ToggleExamStatusAsync(examId, teacherId);
        if (!result) return Forbid();
        return Ok();
    }

    // GET: api/exams/{examId}/attempts
    [HttpGet("{examId}/attempts")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> GetAttempts(int examId)
    {
        var teacherIdString = User.FindFirstValue("TeacherId");
        if (string.IsNullOrEmpty(teacherIdString))
            return Unauthorized("Teacher ID not found in token");
        var teacherId = Guid.Parse(teacherIdString);
        var attempts = await _examService.GetExamAttemptsAsync(examId, teacherId);
        return Ok(attempts);
    }
    // POST: api/exams/{examId}/duplicate
    [HttpPost("{examId}/duplicate")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Duplicate(int examId)
    {
        var teacherIdString = User.FindFirstValue("TeacherId");
        if (string.IsNullOrEmpty(teacherIdString))
            return Unauthorized("Teacher ID not found in token");
        var teacherId = Guid.Parse(teacherIdString);
        var newExam = await _examService.DuplicateExamAsync(examId, teacherId);
        return Ok(newExam);
    }
    // GET: api/exams/my-exams
    [HttpGet("my-exams")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> GetMyExams()
    {
        var teacherIdString = User.FindFirstValue("TeacherId");
        if (string.IsNullOrEmpty(teacherIdString))
            return Unauthorized("Teacher ID not found in token");
        var teacherId = Guid.Parse(teacherIdString);
        var exams = await _examService.GetMyExamsAsync(teacherId);
        return Ok(exams);
    }

    // GET: api/exams/1006/details
    [HttpGet("{examId}/details")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> GetMyExamDetails(int examId)
    {
        var teacherIdString = User.FindFirstValue("TeacherId");
        if (string.IsNullOrEmpty(teacherIdString))
            return Unauthorized("Teacher ID not found in token");
        var teacherId = Guid.Parse(teacherIdString);
        var examDto = await _examService.GetMyExamDetailsAsync(examId, teacherId);

        if (examDto == null)
        {
            return NotFound("Exam not found or you do not have permission to view it.");
        }

        return Ok(examDto);
    }
     
    [HttpGet("{examId}/results")]
    [Authorize(Roles = "Teacher")]
    public async Task<ActionResult<IEnumerable<StudentExamResultDto>>> GetExamResults(int examId)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        if (teacher == null) return Unauthorized("Teacher profile not found.");

       
        var exam = await _unitOfWork.Repository<Exam>().GetByIdAsync(examId);
        if (exam == null) return NotFound("Exam not found.");

       
        var courseSpec = new  CourseOwnershipSpec(exam.CourseId.Value, teacher.Id);
        if (await _unitOfWork.Repository<Course>().FristOrDefaultAsync(courseSpec) == null)
        {
            return Forbid("You can only view results for your own exams.");
        }

       
        var attemptsSpec = new  AttemptByExamIdSpec(examId);
        var attempts = await _unitOfWork.Repository<ExamAttempt>().GetAllWithSpecAsync(attemptsSpec);

       
        var resultsDto = _mapper.Map<IEnumerable<StudentExamResultDto>>(attempts);
        return Ok(resultsDto);
    }
    [HttpPatch("{id}/Publish")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> PublishExam(int id)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        var spec = new ExamOwnershipSpec(id, teacher.Id);
        var exam = await _unitOfWork.Repository<Exam>().FristOrDefaultAsync(spec);

        if (exam == null) return Forbid("Exam not found or you don't own it.");

        if (exam.ExamStatus == ExamStatus.Published)
            return BadRequest("Exam is already a Published.");

        exam.ExamStatus = ExamStatus.Published;
        _unitOfWork.Repository<Exam>().Update(exam);
        await _unitOfWork.Complete();

        return Ok(new { message = "Exam published successfully and is now a published." });
    }
    [HttpPatch("{id}/Draft")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> DraftExam(int id)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        var spec = new ExamOwnershipSpec(id, teacher.Id);
        var exam = await _unitOfWork.Repository<Exam>().FristOrDefaultAsync(spec);

        if (exam == null) return Forbid("Exam not found or you don't own it.");

        if (exam.ExamStatus == ExamStatus.Draft)
            return BadRequest("Exam is already a Drafted.");

        exam.ExamStatus = ExamStatus.Draft;
        _unitOfWork.Repository<Exam>().Update(exam);
        await _unitOfWork.Complete();

        return Ok(new { message = "Exam Drafted successfully and now is Drafted." });
    }

   
    private async Task<TeacherProfile> GetCurrentUserTeacherProfileAsync()
    {
        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(appUserId)) return null;
        var spec = new  TeacherByAppUserIdSpecification(appUserId);
        return await _unitOfWork.Repository<TeacherProfile>().FristOrDefaultAsync(spec);
    }

    private async Task<Student> GetCurrentUserStudentProfileAsync()
    {
        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(appUserId)) return null;
        var spec = new StudentByApplicationUserIdSpecification(appUserId);
        return await _unitOfWork.Repository<Student>().FristOrDefaultAsync(spec);
    }
}