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
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

// لاحظ أن المسار متداخل تحت الكورسات، مما يعكس العلاقة الهرمية
[Route("api/courses/{courseId}/announcements")]
[ApiController]
[Authorize]
public class AnnouncementsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IHubContext<NotificationHup> _notificationHubContext;

    public AnnouncementsController(IUnitOfWork unitOfWork, IMapper mapper, IHubContext<NotificationHup> notificationHubContext)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _notificationHubContext = notificationHubContext;
    }

    /// <summary>
    /// للمدرسين: نشر إعلان جديد لكل الطلاب المسجلين في الكورس.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> CreateAnnouncement(int courseId, [FromBody] CreateAnnouncementDto dto)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        if (teacher == null) return Unauthorized("Teacher profile not found.");

        // 1. التحقق من أن المدرس هو مالك هذا الكورس
        var courseSpec = new  CourseOwnershipSpec(courseId, teacher.Id);
        var course = await _unitOfWork.Repository<Course>().FristOrDefaultAsync(courseSpec);
        if (course == null)
        {
            return Forbid("You can only post announcements to your own courses.");
        }

        // 2. إنشاء وحفظ الإعلان
        var announcement = new Announcement
        {
            Title = dto.Title,
            Content = dto.Content,
            CourseId = courseId
        };
        await _unitOfWork.Repository<Announcement>().AddAsync(announcement);
        await _unitOfWork.Complete();

        // --- 3. تفعيل نظام الإشعارات ---
        // جلب كل الطلاب المسجلين في هذا الكورس لإرسال إشعار لهم
        var enrollmentsSpec = new  EnrollmentByCourseSpec(courseId);
        var enrollments = await _unitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(enrollmentsSpec);

        foreach (var enrollment in enrollments)
        {
            // أ. حفظ الإشعار في قاعدة البيانات
            var notification = new Notification
            {
                UserId = enrollment.Student.UserId,
                Message = $"إعلان جديد في كورس '{course.Title}': {announcement.Title}",
                Link = $"/student/courses/{courseId}/announcements",
                Type = NotificationType.NewAnnouncement
            };
            await _unitOfWork.Repository<Notification>().AddAsync(notification);

            // ب. دفع الإشعار الفوري للطالب عبر SignalR
            var notificationDto = _mapper.Map<NotificationResponseDto>(notification);
            await _notificationHubContext.Clients.Group(enrollment.Student.UserId).SendAsync("ReceiveNotification", notificationDto);
        }
        await _unitOfWork.Complete(); // حفظ كل الإشعارات مرة واحدة

        // إرجاع الإعلان الذي تم إنشاؤه
        var responseDto = _mapper.Map<AnnouncementResponseDto>(announcement);
        return CreatedAtAction(nameof(GetAnnouncementsForCourse), new { courseId = courseId }, responseDto);
    }

    /// <summary>
    /// للطلاب والمدرسين: جلب كل إعلانات كورس معين.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Student,Teacher")]
    public async Task<ActionResult<IEnumerable<AnnouncementResponseDto>>> GetAnnouncementsForCourse(int courseId)
    {
        // (قاعدة أمان) التحقق مما إذا كان المستخدم له علاقة بالكورس
        var isAllowed = await IsUserAssociatedWithCourse(courseId);
        if (!isAllowed) return Forbid("You do not have access to this course's announcements.");

        var spec = new  AnnouncementByCourseSpec(courseId);
        var announcements = await _unitOfWork.Repository<Announcement>().GetAllWithSpecAsync(spec);

        var responseDto = _mapper.Map<IEnumerable<AnnouncementResponseDto>>(announcements);
        return Ok(responseDto);
    }

    // --- الدوال المساعدة ---
    
    private async Task<bool> IsUserAssociatedWithCourse(int courseId)
    {
        if (User.IsInRole("Teacher"))
        {
            var teacher = await GetCurrentUserTeacherProfileAsync();
            var spec = new  CourseOwnershipSpec(courseId, teacher.Id);
            return await _unitOfWork.Repository<Course>().FristOrDefaultAsync(spec) != null;
        }
        if (User.IsInRole("Student"))
        {
            var student = await GetCurrentUserStudentProfileAsync();
            var spec = new  StudentEnrollmentInCourseSpec(courseId, student.Id);
            return await _unitOfWork.Repository<Enrollment>().FristOrDefaultAsync(spec) != null;
        }
        return false;
    }
    private async Task<Student> GetCurrentUserStudentProfileAsync()
    {
        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(appUserId)) return null;
        var spec = new StudentByApplicationUserIdSpecification(appUserId);
        return await _unitOfWork.Repository<Student>().FristOrDefaultAsync(spec);
    }

    private async Task<TeacherProfile> GetCurrentUserTeacherProfileAsync()
    {
        var appUserId = User.FindFirstValue("TeacherId") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(appUserId)) return null;
        var spec = new TeacherByAppUserIdSpecification(appUserId);
        return await _unitOfWork.Repository<TeacherProfile>().FristOrDefaultAsync(spec);
    }
}