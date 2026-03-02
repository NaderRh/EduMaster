using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Entities;
using Core.Enums;
using Core.Repository;
using Core.ServiceContract; 
using Core.Specefications;
using EduMaster.App.Dto;
using EduMaster.App.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

[Authorize(Roles = "Student")]  
[Route("api/bookings")]
[ApiController]
public class BookingsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IHubContext<NotificationHup> _notificationService; 

    public BookingsController(IUnitOfWork unitOfWork, IMapper mapper, IHubContext<NotificationHup> notificationService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _notificationService = notificationService;
    }

     
    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto bookingDto)
    {
        var student = await GetCurrentUserStudentProfileAsync();
        if (student == null) return Unauthorized("Student profile not found.");

        
        
        var lesson = await _unitOfWork.Repository<Lesson>().GetByIdAsync(bookingDto.LessonId);
        if (lesson == null) return NotFound("Lesson not found.");
        var lessonEndTime = lesson.StartTime.AddMinutes(lesson.DurationMinutes);
        if (lessonEndTime <= DateTime.UtcNow) return BadRequest("This lesson is in the past and cannot be booked.");

        
        var enrollmentSpec = new EnrollmentByStudentAndCourseSpec(student.Id, lesson.CourseId);
        if (await _unitOfWork.Repository<Enrollment>().GetByIdWithSpecAsync(enrollmentSpec) != null)
            return BadRequest("You are already enrolled in the full course.");

        
        var bookingSpec = new BookingByStudentAndLessonSpec(student.Id, bookingDto.LessonId);
        if (await _unitOfWork.Repository<Booking>().GetByIdWithSpecAsync(bookingSpec) != null)
            return BadRequest("You have already booked this lesson.");
       

        
        var newBooking = new Booking
        {
            StudentId = student.Id,
            LessonId = bookingDto.LessonId,
            BookingTime = DateTime.UtcNow,
            Status = BookingStatus.Confirmed  
        };

        await _unitOfWork.Repository<Booking>().AddAsync(newBooking);
        await _unitOfWork.Complete();

       
                var notification = new Notification
                {
                    UserId = student.User.Id,
                    Message = $"هناك حجز جديد : '{student.User.FullName}' بواسطة الطالب {lesson.Title} في درس.",
                    Link = $"/Lessons/{lesson.Id}",
                    Type = NotificationType.NewLessonBooking
                };
               
            
                await _unitOfWork.Repository<Notification>().AddAsync(notification);
            
            await _unitOfWork.Complete();

            {
                var notificationDto = _mapper.Map<NotificationResponseDto>(notification);
                await _notificationService.Clients
                    .Group(notification.UserId)  
                    .SendAsync("ReceiveNotification", notificationDto);
           
            }

        return Ok(new { message = "Booking confirmed successfully!" });
    }

   
    [HttpGet("my-bookings")]
    public async Task<ActionResult<IEnumerable<BookingResponseDto>>> GetMyBookings()
    {
        var student = await GetCurrentUserStudentProfileAsync();
        if (student == null) return Unauthorized();

        var spec = new BookingByStudentSpec(student.Id);
        var bookings = await _unitOfWork.Repository<Booking>().GetAllWithSpecAsync(spec);

        var responseDto = _mapper.Map<IEnumerable<BookingResponseDto>>(bookings);
        return Ok(responseDto);
    }

    
    [HttpDelete("{bookingId}")]
    public async Task<IActionResult> CancelBooking(int bookingId)
    {
        var student = await GetCurrentUserStudentProfileAsync();
        if (student == null) return Unauthorized();

        var booking = await _unitOfWork.Repository<Booking>().GetByIdAsync(bookingId);

       
        if (booking == null || booking.StudentId != student.Id)
        {
            return Forbid("Booking not found or you are not the owner.");
        }
        if (booking.Status == BookingStatus.Cancelled)
            return BadRequest("This booking has already been cancelled.");

        

        booking.Status = BookingStatus.Cancelled;
        _unitOfWork.Repository<Booking>().Update(booking);
        await _unitOfWork.Complete();

        var notification = new Notification
        {
            UserId = student.User.Id,
            Message = $"تم الغاء الحجز: '{student.User.FullName}' بواسطة الطالب .",
            Link = $"/Lessons/Delete/Booking",
            Type = NotificationType.NewLessonBooking
        };


        await _unitOfWork.Repository<Notification>().AddAsync(notification);

        await _unitOfWork.Complete();

        {
            var notificationDto = _mapper.Map<NotificationResponseDto>(notification);
            await _notificationService.Clients
                .Group(notification.UserId)
                .SendAsync("ReceiveNotification", notificationDto);

        }

        return Ok(new { message = "Booking cancelled successfully." });
    }

     
    private async Task<Student?> GetCurrentUserStudentProfileAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return null;
        var spec = new StudentByUserIdSpec(userId);  
        return await _unitOfWork.Repository<Student>().GetByIdWithSpecAsync(spec);
    }
}