using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Enums;
using Core.Repository;
using Core.Specefications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repository.Repository;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

[Route("api/notifications")]
[ApiController]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public NotificationsController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
     
    /// جلب كل الإشعارات الخاصة بالمستخدم الذي سجل دخوله.
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<NotificationResponseDto>>> GetMyNotifications()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var spec = new  NotificationSpecefication(userId);
        var notifications = await _unitOfWork.Repository<Notification>().GetAllWithSpecAsync(spec);
        return Ok(_mapper.Map<IEnumerable<NotificationResponseDto>>(notifications));
    }

   
    /// جلب عدد الإشعارات غير المقروءة.
    
    [HttpGet("unread-count")]
    public async Task<ActionResult<int>> GetUnreadCount()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
       
        var spec = new  NotificationSpecefication(userId);
        var allNotifications = await _unitOfWork.Repository<Notification>().GetAllWithSpecAsync(spec);
        var unreadCount = allNotifications.Count(n => !n.IsRead);
        return Ok(unreadCount);
    }

    
    /// تحديد إشعار معين كـ "مقروء".
    
    [HttpPatch("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var notification = await _unitOfWork.Repository<Notification>().GetByIdAsync(id);

        // التحقق من أن الإشعار موجود وأن المستخدم هو المالك
        if (notification == null || notification.UserId != userId)
        {
            return NotFound("Notification not found or you don't have permission.");
        }

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            _unitOfWork.Repository<Notification>().Update(notification);
            await _unitOfWork.Complete();
        }

        return NoContent();
    }

    
    /// تحديد كل الإشعارات كـ "مقروءة".
    
    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var spec = new NotificationSpecefication(userId);
        var notifications = await _unitOfWork.Repository<Notification>().GetAllWithSpecAsync(spec);

        foreach (var notification in notifications)
        {
            if (!notification.IsRead)
            {
                notification.IsRead = true;
                _unitOfWork.Repository<Notification>().Update(notification);
            }
        }
        await _unitOfWork.Complete();

        return NoContent();
    }
}

