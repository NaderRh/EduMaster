using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Enums;  
using Core.Repository;
using Core.Specefications;
using EduMaster.App.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

[Route("api/enrollments")]
[ApiController]
[Authorize]
public class EnrollmentsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IHubContext<NotificationHup> _notificationHupContext;

    public EnrollmentsController(IUnitOfWork unitOfWork, IMapper mapper,IHubContext<NotificationHup> notificationHupContext)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _notificationHupContext = notificationHupContext;
    }

     [HttpPost]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> EnrollInCourse([FromBody] CreateEnrollmentDto dto)
    {
        var student = await GetCurrentUserStudentProfileAsync();
        if (student == null)
            return Unauthorized("Student profile not found.");

        if (student.GradeLevelId == null)
            return BadRequest("Please set your grade level in your profile before enrolling.");
        var courseSpec=new CourseByTeacherIdSpec(dto.CourseId);
        var course = await _unitOfWork.Repository<Course>().GetByIdWithSpecAsync(courseSpec);
        if (course == null)
            return NotFound("Course not found.");

      
        if (course.Status != CourseStatus.Published)
        {
            return BadRequest("This course is not available for enrollment at the moment.");
        }

       
        if (student.GradeLevelId != course.GradeLevelId)
        {
            return Forbid("This course is not available for your grade level.");
        }

       
        var existingEnrollmentSpec = new  StudentEnrollmentInCourseSpec(dto.CourseId, student.Id);
        if (await _unitOfWork.Repository<Enrollment>().FristOrDefaultAsync(existingEnrollmentSpec) != null)
        {
            return BadRequest("You are already enrolled in this course.");
        }

        
        var enrollment = new Enrollment
        {
            StudentId = student.Id,
            CourseId = dto.CourseId,
            PricePaid = course.Price,  
            Status = EnrollmentStatus.Active
        };

        await _unitOfWork.Repository<Enrollment>().AddAsync(enrollment);
        await _unitOfWork.Complete();

        var notificationForTeacher = new Notification
        {
            UserId = course.Teacher.UserId,  
            Message = $"طالب جديد ({student.User.FullName}) التحق بكورسك: {course.Title}",
            Link = $"/teacher/courses/{course.Id}/students", 
            Type = NotificationType.NewEnrollment
        };
        await _unitOfWork.Repository<Notification>().AddAsync(notificationForTeacher);
        await _unitOfWork.Complete();  

        var notificationDto = _mapper.Map<NotificationResponseDto>(notificationForTeacher);
        await _notificationHupContext.Clients.Groups(course.Teacher.UserId).SendAsync("ReceivedNotification", notificationDto);

        return Ok(new { message = "Successfully enrolled in the course." });

        
    }
 
    [HttpGet("my-courses")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<IEnumerable<MyCourseResponseDto>>> GetMyCourses()
    {
        var student = await GetCurrentUserStudentProfileAsync();
        if (student == null)
            return Unauthorized("Student profile not found.");

        var spec = new  EnrollmentsForStudentSpec(student.Id);
        var enrollments = await _unitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(spec);

        var myCoursesDto = _mapper.Map<IEnumerable<MyCourseResponseDto>>(enrollments);
        return Ok(myCoursesDto);
    }

    
    [HttpGet("status/{courseId}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> CheckEnrollmentStatus(int courseId)
    {
        var student = await GetCurrentUserStudentProfileAsync();
        if (student == null) return Ok(new { isEnrolled = false });
        var spec = new  StudentEnrollmentInCourseSpec(courseId, student.Id);
        var enrollment = await _unitOfWork.Repository<Enrollment>().FristOrDefaultAsync(spec);

        return Ok(new { isEnrolled = enrollment != null });
    }

    
    [HttpDelete("{courseId}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> CancelEnrollment(int courseId)
    {
        var student = await GetCurrentUserStudentProfileAsync();
        if (student == null) return Unauthorized("Student profile not found.");

        var spec = new  StudentEnrollmentInCourseSpec(courseId, student.Id);
        var enrollment = await _unitOfWork.Repository<Enrollment>().FristOrDefaultAsync(spec);

        if (enrollment == null)
            return NotFound("You are not enrolled in this course.");

        // (قاعدة عمل اختيارية) منع الإلغاء بعد فترة معينة
        // if ((DateTime.UtcNow - enrollment.EnrollmentDate).TotalDays > 2)
        // {
        //     return BadRequest("You can no longer cancel this enrollment.");
        // }

        _unitOfWork.Repository<Enrollment>().Delete(enrollment);
        await _unitOfWork.Complete();

        return NoContent(); 
    }
 
    private async Task<Student> GetCurrentUserStudentProfileAsync()
    {
        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(appUserId)) return null;
        var spec = new  StudentByApplicationUserIdSpecification(appUserId);
        return await _unitOfWork.Repository<Student>().FristOrDefaultAsync(spec);
    }

    private async Task<TeacherProfile> GetCurrentUserTeacherProfileAsync()
    {
        var appUserId = User.FindFirstValue("TeacherId") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(appUserId)) return null;
        var spec = new  TeacherByAppUserIdSpecification(appUserId);
        return await _unitOfWork.Repository<TeacherProfile>().FristOrDefaultAsync(spec);
    }
}