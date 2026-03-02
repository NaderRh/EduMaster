using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Enums;  
using Core.Repository;
using Core.Specefications;
using EduMaster.App.Dto;
using EduMaster.App.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

[Route("api/courses")]
[ApiController]
public class CoursesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IHubContext<NotificationHup> _notificationHubContext;

    public CoursesController(IUnitOfWork unitOfWork, IMapper mapper,IHubContext<NotificationHup> notificationHubContext)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _notificationHubContext = notificationHubContext;
    }

    
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CourseResponseDto>>> GetAllCourses()
    {
        var spec = new PublishedCoursesSpec();
        var courses = await _unitOfWork.Repository<Course>().GetAllWithSpecAsync(spec);
        return Ok(_mapper.Map<IEnumerable<CourseResponseDto>>(courses));
    }

      
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<CourseResponseDto>> GetCourse(int id)
    {
        var spec = new CourseWithDetailsSpec(id);
        var course = await _unitOfWork.Repository<Course>().GetByIdWithSpecAsync(spec);

       
        if (course == null || course.Status != CourseStatus.Published)
        {
            return NotFound("Course not found or it is not published yet.");
        }

        return Ok(_mapper.Map<CourseResponseDto>(course));
    }

    
    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public async Task<ActionResult<CourseResponseDto>> CreateCourse([FromBody] CreateCourseDto createDto)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        if (teacher == null) return Unauthorized("Teacher profile not found.");

        var course = _mapper.Map<Course>(createDto);
        course.TeacherId = teacher.Id;
        course.Status = CourseStatus.Draft;  

        await _unitOfWork.Repository<Course>().AddAsync(course);
        await _unitOfWork.Complete();

        
        var responseSpec = new  CourseWithDetailsSpec(course.Id);
        var createdCourse = await _unitOfWork.Repository<Course>().FristOrDefaultAsync(responseSpec);

        return CreatedAtAction(nameof(GetCourse), new { id = createdCourse.Id }, _mapper.Map<CourseResponseDto>(createdCourse));
    }

    
    [HttpPut("{id}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseDto updateDto)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        var spec = new CourseOwnershipSpec(id, teacher.Id);
        var course = await _unitOfWork.Repository<Course>().FristOrDefaultAsync(spec);

        if (course == null) return Forbid("Course not found or you don't own it.");

        
        if (course.Status == CourseStatus.Published)
            return BadRequest("Cannot update a published course. Please unpublish it first.");

        _mapper.Map(updateDto, course);
        _unitOfWork.Repository<Course>().Update(course);
        await _unitOfWork.Complete();

        return NoContent();
    }
    
    [HttpPatch("{id}/publish")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> PublishCourse(int id)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        var spec = new CourseOwnershipSpec(id, teacher.Id);
        var course = await _unitOfWork.Repository<Course>().FristOrDefaultAsync(spec);

        if (course == null) return Forbid("Course not found or you don't own it.");

        if (course.Status == CourseStatus.Published)
            return BadRequest("Course is already published.");

        course.Status = CourseStatus.Published;
        _unitOfWork.Repository<Course>().Update(course);
        await _unitOfWork.Complete();

        var studentSpec = new  StudentByGradeLevelSpec(course.GradeLevelId);
        var students = await _unitOfWork.Repository<Student>().GetAllWithSpecAsync(studentSpec);

        var courseSpec=new CourseByTeacherIdSpec(teacher.Id);
        var courses = await _unitOfWork.Repository<Course>().GetByIdWithSpecAsync(courseSpec);

        if (students.Any())
        {
            var notificationsToSave = new List<Notification>();

          
            foreach (var student in students)
            {
                var notification = new Notification
                {
                    UserId = student.User.Id,
                    Message = $"ﬂÊ—” ÃœÌœ „ «Õ ·”‰ ﬂ «·œ—«”Ì…: '{courses.Title}' »Ê«”ÿ… «·„œ—” {courses.Teacher.AppUser.FullName}.",
                    Link = $"/courses/{courses.Id}",
                    Type = NotificationType.NewCourseAvailable
                };
                notificationsToSave.Add(notification);
            }

            
            foreach (var notification in notificationsToSave)
            {
                await _unitOfWork.Repository<Notification>().AddAsync(notification);
            }
            await _unitOfWork.Complete();

            
            foreach (var notification in notificationsToSave)
            {
                var notificationDto = _mapper.Map<NotificationResponseDto>(notification);
                await _notificationHubContext.Clients
                    .Group(notification.UserId)  
                    .SendAsync("ReceiveNotification", notificationDto);
            }
        }

        return Ok(new { message = "Successfully enrolled in the course." });

       
    }

    
    [HttpGet("my-courses")]
    [Authorize(Roles = "Teacher")]
    public async Task<ActionResult<IEnumerable<CourseResponseDto>>> GetMyCourses()
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        if (teacher == null) return Unauthorized("Teacher profile not found.");

        var spec = new CourseByTeacherIdSpec(teacher.Id);
        var courses = await _unitOfWork.Repository<Course>().GetAllWithSpecAsync(spec);

        return Ok(_mapper.Map<IEnumerable<CourseResponseDto>>(courses));
    }
     
    [HttpDelete("{id}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        var spec = new  CourseOwnershipSpec(id, teacher.Id);
        var course = await _unitOfWork.Repository<Course>().FristOrDefaultAsync(spec);

        if (course == null) return Forbid("Course not found or you don't own it.");

        _unitOfWork.Repository<Course>().Delete(course);
        await _unitOfWork.Complete();

        return NoContent();
    }
     
    [HttpPatch("{id}/unpublish")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> UnpublishCourse(int id)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        var spec = new  CourseOwnershipSpec(id, teacher.Id);
        var course = await _unitOfWork.Repository<Course>().FristOrDefaultAsync(spec);

        if (course == null) return Forbid("Course not found or you don't own it.");

        if (course.Status == CourseStatus.Draft)
            return BadRequest("Course is already a draft.");

        course.Status = CourseStatus.Draft;
        _unitOfWork.Repository<Course>().Update(course);
        await _unitOfWork.Complete();

        return Ok(new { message = "Course unpublished successfully and is now a draft." });
    }
    
    [HttpPatch("{id}/archive")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> ArchiveCourse(int id)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        var spec = new  CourseOwnershipSpec(id, teacher.Id);
        var course = await _unitOfWork.Repository<Course>().FristOrDefaultAsync(spec);

        if (course == null) return Forbid("Course not found or you don't own it.");

        course.Status = CourseStatus.Archived;
        _unitOfWork.Repository<Course>().Update(course);
        await _unitOfWork.Complete();

        return Ok(new { message = "Course archived successfully." });
    }
   
    [HttpGet("{id}/students")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> GetEnrolledStudents(int id)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
 
        var courseSpec = new  CourseOwnershipSpec(id, teacher.Id);
        if (await _unitOfWork.Repository<Course>().FristOrDefaultAsync(courseSpec) == null)
        {
            return Forbid("Course not found or you don't own it.");
        }

        
        var enrollmentsSpec = new  EnrollmentByCourseSpec(id);  
        var enrollments = await _unitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(enrollmentsSpec);

        
        var students = enrollments.Select(e => e.Student);
        var studentDtos = _mapper.Map<IEnumerable<StudentResponseDto>>(students);  

        return Ok(studentDtos);
    }

    private async Task<TeacherProfile> GetCurrentUserTeacherProfileAsync()
    {
        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(appUserId)) return null;
        var spec = new  TeacherByAppUserIdSpecification(appUserId);
        return await _unitOfWork.Repository<TeacherProfile>().FristOrDefaultAsync(spec);
    }
}