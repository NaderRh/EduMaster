using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Entities;
using Core.Enums;
using Core.Repository;
using Core.Specefications;
using EduMaster.App.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

[Route("api/reviews")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IHubContext<NotificationHup> _notificationHubContext;
    private readonly UserManager<AppUser> _userManager;

    public ReviewsController(IUnitOfWork unitOfWork, IMapper mapper, IHubContext<NotificationHup> notificationHubContext, UserManager<AppUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _notificationHubContext = notificationHubContext;
        _userManager = userManager;
    }

     
    [HttpPost]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> CreateReview(Guid teacherId, [FromBody] CreateOrUpdateReviewDto dto)
    {
        var student = await GetCurrentUserStudentProfileAsync();
        if (student == null) return Unauthorized("Student profile not found.");

        
        var enrollmentSpec = new EnrollmentForStudentInTeacherCourse(teacherId, student.Id);
        var isEnrolledInCourse = await _unitOfWork.Repository<Enrollment>().GetByIdWithSpecAsync(enrollmentSpec)!=null;
         
        var bookingSpec = new BookingForStudentWithTeacherSpec(teacherId, student.Id);
        var hasBookedLesson = await _unitOfWork.Repository<Booking>().GetByIdWithSpecAsync(bookingSpec)!=null;
         
        
        bool isEligiableToReview = isEnrolledInCourse || hasBookedLesson;
        
         if (!isEligiableToReview)
        { 
            return Forbid("You can only review teachers you have taken courses or booked lessons with."); 
        }

         
        var existingReviewSpec = new StudentReviewForTeacherSpec(teacherId, student.Id);
        if (await _unitOfWork.Repository<Review>().FristOrDefaultAsync(existingReviewSpec) != null)
        {
            return BadRequest("You have already reviewed this teacher.");
        }

        
        var review = _mapper.Map<Review>(dto);
        review.TeacherId = teacherId;
        review.StudentId = student.Id;
        review.State = ReviewState.Published;

        await _unitOfWork.Repository<Review>().AddAsync(review);
        await _unitOfWork.Complete();

        
        await UpdateTeacherRating(teacherId);

        
        review.Student = student;
        var responseDto = _mapper.Map<ReviewResponseDto>(review);
        var teacherSpec = new TeacherByUserSpec(teacherId);
        var teacher = await _unitOfWork.Repository<TeacherProfile>().GetByIdWithSpecAsync(teacherSpec);
        var notification = new Notification
        {
            UserId = teacher.UserId,
            Message = $"لقد حصلت على تقييم جديد من الطالب '{student.User.FullName}'.",
            Link = $"/teacher/reviews",  
            Type = NotificationType.NewReview  
        };
        await _unitOfWork.Repository<Notification>().AddAsync(notification);
        await _unitOfWork.Complete();

        
        var notificationDto = _mapper.Map<NotificationResponseDto>(notification);
        await _notificationHubContext.Clients.Group(teacher.UserId).SendAsync("ReceiveNotification", notificationDto);

        return CreatedAtAction(nameof(GetReviewsForTeacher), new { teacherId = teacher.Id }, responseDto);
    }
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetReviewsForTeacher(Guid teacherId)
    {
        var spec = new ReviewByTeacherSpec(teacherId, ReviewState.Published);
        var reviews = await _unitOfWork.Repository<Review>().GetAllWithSpecAsync(spec);
        var responseDto = _mapper.Map<IEnumerable<ReviewResponseDto>>(reviews);
        return Ok(responseDto);
    }


    [HttpPut]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> UpdateReview(Guid teacherId, [FromBody] CreateOrUpdateReviewDto dto)
    {
        var student = await GetCurrentUserStudentProfileAsync();
        if (student == null) return Unauthorized("Student profile not found.");

        var spec = new StudentReviewForTeacherSpec(teacherId, student.Id);
        var review = await _unitOfWork.Repository<Review>().FristOrDefaultAsync(spec);

        if (review == null) return NotFound("You have not reviewed this teacher yet.");

        _mapper.Map(dto, review);
        _unitOfWork.Repository<Review>().Update(review);
        await _unitOfWork.Complete();

        await UpdateTeacherRating(teacherId);

        return NoContent();  
    }
 
    [HttpDelete("{reviewId}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> DeleteReview(Guid reviewId)
    {
        var student = await GetCurrentUserStudentProfileAsync();
        if (student == null) return Unauthorized("Student profile not found.");

        var spec = new StudentReviewForTeacherSpec(reviewId, student.Id);
        var review = await _unitOfWork.Repository<Review>().FristOrDefaultAsync(spec);

        if (review == null) return Forbid("Review not found or you don't own it.");

        review.State = ReviewState.DeletedByUser; 
        review.DeletedAt = DateTime.UtcNow;

        _unitOfWork.Repository<Review>().Update(review);
        await _unitOfWork.Complete();

        await UpdateTeacherRating(review.TeacherId);
        return NoContent();
    }
    [HttpPatch("{reviewId}/hide")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> HideReview(Guid reviewId, [FromBody] HideReviewDto dto)
    {
        var admin = await GetCurrentUserAdmin();  
        if (admin == null) return Unauthorized();

        var review = await _unitOfWork.Repository<Review>().GetByIdAsync(reviewId);
        if (review == null) return NotFound("Review not found.");
        review.State = ReviewState.HiddenByAdmin;
        review.ReasonForHiding = dto.Reason;
        review.DeletedByUserId = admin.Id;  
        review.DeletedAt = DateTime.UtcNow;

        _unitOfWork.Repository<Review>().Update(review);
        await _unitOfWork.Complete();

        await UpdateTeacherRating(review.TeacherId);
        return NoContent();
    }






    private async Task UpdateTeacherRating(Guid teacherId)
    {
        var teacher = await _unitOfWork.Repository<TeacherProfile>().GetByIdAsync(teacherId);
        if (teacher == null) return;

        var reviewsSpec = new ReviewByTeacherSpec(teacherId);
        var allReviews = await _unitOfWork.Repository<Review>().GetAllWithSpecAsync(reviewsSpec);

        if (allReviews.Any())
        {
            var averageRating = allReviews.Average(r => r.Rating);
            teacher.Rating = (decimal)averageRating;
        }
        else
        {
            teacher.Rating = 0; 
        }

        _unitOfWork.Repository<TeacherProfile>().Update(teacher);
        await _unitOfWork.Complete();
    }
    private async Task<Student> GetCurrentUserStudentProfileAsync()
    {
        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(appUserId)) return null;
        var spec = new StudentByApplicationUserIdSpecification(appUserId);
        return await _unitOfWork.Repository<Student>().FristOrDefaultAsync(spec);
    }
    private async Task<AppUser> GetCurrentUserAdmin()
    {
        var appUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(appUser))
        {
            return null;
        }
        return await _userManager.FindByIdAsync(appUser);
    }
}