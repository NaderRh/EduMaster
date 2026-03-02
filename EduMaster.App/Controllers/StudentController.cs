using AutoMapper;
using Core.Enteties;
using Core.Entities;
using Core.Repository;
using Core.Specefications;
using EduMaster.App.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduMaster.App.Controllers
{
    [Authorize(Roles = "Student")] // تأمين كل الـ Controller للطلاب فقط
    [Route("api/student")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;

        // Constructor نظيف يعتمد على UnitOfWork
        public StudentController(IUnitOfWork unitOfWork, IMapper mapper, UserManager<AppUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }

        // --- Endpoints ---

        [HttpGet("my-profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            var student = await GetCurrentUserStudentProfileAsync();
            if (student == null) return NotFound("Student profile not found.");

            // استخدم AutoMapper لتحويل الكيان إلى DTO
            var studentDto = _mapper.Map<studentdto>(student);
            return Ok(studentDto);
        }

        [HttpGet("my-courses")]
        public async Task<IActionResult> GetMyCourses()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            // 2. ابحث عن ملف الطالب الشخصي للحصول على الـ ID الأساسي
            var studentSpec = new StudentByUserIdSpec(userId);
            var student = await _unitOfWork.Repository<Student>().GetByIdWithSpecAsync(studentSpec);
            if (student == null) return NotFound("Student profile not found.");

            // 3. استخدم الـ Specification الجديد لجلب تسجيلات الطالب مع بيانات الدورات
            var enrollmentsSpec = new EnrollmentsForStudentWithCourseSpec(student.Id);
            var enrollments = await _unitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(enrollmentsSpec);

            // 4. استخرج الدورات من قائمة التسجيلات
            var courses = enrollments.Select(e => e.Course).ToList();

            // 5. حول الكيانات إلى DTOs باستخدام AutoMapper لإرجاعها للـ Frontend
            var courseDtos = _mapper.Map<IEnumerable<CourseResponseDto>>(courses);

            return Ok(courseDtos);
        }

        [HttpGet("my-schedule")]
        public async Task<IActionResult> GetMyUpcomingSchedule()
        {
            var student = await GetCurrentUserStudentProfileAsync();
            if (student == null) return Unauthorized();

            // 1. أولاً، جلب كل تسجيلات الطالب
            var enrollmentSpec = new EnrollmentsForStudentSpec(student.Id); // Spec بسيط لجلب التسجيلات
            var enrollments = await _unitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(enrollmentSpec);

            // 2. من قائمة التسجيلات، استخرج IDs الدورات فقط
            var myCourseIds = enrollments.Select(e => e.CourseId.Value).ToList();

            // إذا لم يكن مسجلاً في أي دورات، أرجع قائمة فارغة
            if (!myCourseIds.Any())
            {
                return Ok(new List<LessonResponseDto>());
            }

            // 3. الآن، استخدم الـ Specification الجديد مع قائمة IDs الدورات
            var lessonsSpec = new UpcomingLessonsForStudentSpec(myCourseIds);
            var lessons = await _unitOfWork.Repository<Lesson>().GetAllWithSpecAsync(lessonsSpec);

            var lessonDtos = _mapper.Map<IEnumerable<LessonResponseDto>>(lessons);

            return Ok(lessonDtos);
        }

        [HttpPost("enroll/{courseId}")]
        public async Task<IActionResult> EnrollInCourse(int courseId)
        {
            var student = await GetCurrentUserStudentProfileAsync();
            if (student == null) return Unauthorized();

            // التحقق من أن الكورس موجود وأن الطالب غير مسجل فيه بالفعل
            var existingEnrollmentSpec = new EnrollmentByStudentAndCourseSpec(student.Id, courseId);
            var existingEnrollment = await _unitOfWork.Repository<Enrollment>().GetByIdWithSpecAsync(existingEnrollmentSpec);
            if (existingEnrollment != null)
                return BadRequest("You are already enrolled in this course.");

            var course = await _unitOfWork.Repository<Course>().GetByIdAsync(courseId);
            if (course == null) return NotFound("Course not found.");

            var enrollment = new Enrollment
            {
                StudentId = student.Id,
                CourseId = courseId,
                EnrollmentDate = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Enrollment>().AddAsync(enrollment);
            await _unitOfWork.Complete();

            return Ok(new { message = "Successfully enrolled in the course." });
        }
        [HttpDelete("delete-my-account")]
        public async Task<IActionResult> DeleteMyAccount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return Unauthorized();

            // حذف الحساب من نظام Identity سيؤدي إلى حذف السجلات المرتبطة به
            // (بناءً على إعدادات OnDelete في الـ Configuration)
            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                return BadRequest("Failed to delete account.");
            }

            return NoContent();
        }

        // --- Private Helper Method ---

        /// <summary>
        /// Gets the full Student profile for the currently logged-in user.
        /// </summary>
        private async Task<Student?> GetCurrentUserStudentProfileAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }
            var spec = new StudentByUserIdSpec(userId);
            return await _unitOfWork.Repository<Student>().GetByIdWithSpecAsync(spec);
        }
    }
}