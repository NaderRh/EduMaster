using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Enums;
using Core.Repository;
using Core.Specefications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

[Route("api/dashboard")]
[ApiController]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DashboardController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

   
    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        if (User.IsInRole("Teacher"))
        {
            var teacher = await GetCurrentUserTeacherProfileAsync();
            if (teacher == null) return Unauthorized("Teacher profile not found.");
            return Ok(await GetTeacherDashboardAsync(teacher));
        }

        if (User.IsInRole("Student"))
        {
            var student = await GetCurrentUserStudentProfileAsync();
            if (student == null) return Unauthorized("Student profile not found.");
            return Ok(await GetStudentDashboardAsync(student));
        }

        return BadRequest("User role is not supported for dashboard.");
    }

     
    private async Task<TeacherDashboardDto> GetTeacherDashboardAsync(TeacherProfile teacher)
    {
      
        var coursesSpec = new  CourseByTeacherIdSpec(teacher.Id);
        var courses = await _unitOfWork.Repository<Course>().GetAllWithSpecAsync(coursesSpec);

        var enrollmentsSpec = new EnrollmentByTeacherSpec(teacher.Id);
        var enrollments = await _unitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(enrollmentsSpec);

        var reviewsSpec = new  ReviewByTeacherSpec(teacher.Id);
        var reviews = await _unitOfWork.Repository<Review>().GetAllWithSpecAsync(reviewsSpec);

        
        var upcomingBookingsSpec = new  UpCommingBookingsForTeacherSpec(teacher.Id, 5); 
        var upcomingBookings = await _unitOfWork.Repository<Booking>().GetAllWithSpecAsync(upcomingBookingsSpec);

        var dashboard = new TeacherDashboardDto
        {
            TotalCourses = courses.Count(),
            TotalUniqueStudents = enrollments.Select(e => e.StudentId).Distinct().Count(),
            AverageRating = teacher.Rating,
            UpComingBookingCounts = await _unitOfWork.Repository<Booking>().CountAsync(new  UpCommingBookingsForTeacherSpec(teacher.Id, 100)), // عد كل الحجوزات
            UpComingBooking = _mapper.Map<List<UpComingBookingDto>>(upcomingBookings),
            RecentReviews = _mapper.Map<List<RecentReviewDto>>(reviews.Take(5))  
        };

        return dashboard;
    }

   
    private async Task<StudentDashboradDto> GetStudentDashboardAsync(Student student)
    {
        
        var enrollmentsSpec = new  EnrollmentsForStudentSpec(student.Id);
        var enrollments = await _unitOfWork.Repository<Enrollment>().GetAllWithSpecAsync(enrollmentsSpec);
        var courseIds = enrollments.Select(e => e.CourseId.Value).ToList();

        Lesson nextLesson = null;
        if (courseIds.Any())
        {
            var spec = new NextUpComingLessonForStudentSpec(courseIds);
            nextLesson = await _unitOfWork.Repository<Lesson>().FristOrDefaultAsync(spec);
        }



        var resultsSpec = new  RecentAttemptsByStudentsSpec(student.Id, 3);  
        var recentResults = await _unitOfWork.Repository<ExamAttempt>().GetAllWithSpecAsync(resultsSpec);

        var dashboard = new StudentDashboradDto
        {
            ActiveCoursesCount = enrollments.Count(e => e.Status == EnrollmentStatus.Active),
            NextUpComingLesson = _mapper.Map<UpComingLessonDto>(nextLesson),
            RecentExamResults = _mapper.Map<List<RecentExamResultDto>>(recentResults)
        };

        return dashboard;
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
        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(appUserId)) return null;
        var spec = new TeacherByAppUserIdSpecification(appUserId);
        return await _unitOfWork.Repository<TeacherProfile>().FristOrDefaultAsync(spec);
    }
}