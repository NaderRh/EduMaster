using Azure.Core;
using Core.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System;
using Core.Enteties;
using Core.Specefications;
using EducationalPlatform.DTO;
using Microsoft.AspNetCore.Identity;
using Core.Entities;
using System.Net;
using Core.Enums;

[ApiController]
[Route("api/[controller]")]
public class ZoomController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly IZoomService _zoomService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<AppUser> _userManager;

    
    private readonly ILogger<ZoomController> _logger;

    public ZoomController(IConfiguration configuration, IZoomService zoomService, IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
    {
        _configuration = configuration;
        _zoomService = zoomService;
        _unitOfWork = unitOfWork;
        _userManager = userManager;

    }
    // Call Back لازم دي الاول وتلقائي هيتفعل ال  
    [HttpGet("connect")]
    [Authorize(Roles = "Teacher")]  
    public IActionResult ConnectToZoom()
    {
        
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized("User is not authenticated.");
        }

      
        var redirectUri = Url.Action(nameof(ZoomCallback), "Zoom", null, Request.Scheme);
        var clientId = _configuration["Zoom:ClientId"];

       
        var zoomAuthUrl = $"https://zoom.us/oauth/authorize?response_type=code&client_id={clientId}&redirect_uri={redirectUri}&state={userId}";

        return Redirect(zoomAuthUrl);
    }

    [HttpGet("callback")]
    public async Task<IActionResult> ZoomCallback([FromQuery] string code, [FromQuery] string state)
    {
        
        var userId = state;
        if (string.IsNullOrEmpty(userId))
        {
            return BadRequest("User identifier is missing.");
        }

        var redirectUri = Url.Action(nameof(ZoomCallback), "Zoom", null, Request.Scheme);
        var tokens = await _zoomService.GetAccessTokenAsync(code, redirectUri);

        if (tokens == null)
        {
            return BadRequest("Failed to authenticate with Zoom.");
        }

      

        var Spec = new TeacherByUserSpec(userId);
        var teacher = await _unitOfWork.Repository<TeacherProfile>().GetByIdWithSpecAsync(Spec);
        if (teacher == null) return NotFound("Teacher profile not found.");

       
        teacher.ZoomAccessToken = tokens.AccessToken;
        teacher.ZoomRefreshToken = tokens.RefreshToken;
        teacher.ZoomTokenExpiryDate = DateTime.UtcNow.AddSeconds(tokens.ExpiresIn);

        _unitOfWork.Repository<TeacherProfile>().Update(teacher);
        await _unitOfWork.Complete();

        
        return Ok("Your Zoom account has been connected successfully!");
    }
    
    [HttpGet("create-meeting")]
    public async Task<IActionResult> CreateMeeting( int lessonId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized("User is not authenticated.");
        }
        var lessonSpec = new LessonSpec(lessonId);
        var lesson = await _unitOfWork.Repository<Lesson>().GetByIdWithSpecAsync(lessonSpec);

        if (lesson.IsOnline != true)
        {
            return BadRequest($"Can Not Create Meeting To This Lesson {lesson.Title}  Because it is not online ");
        }
        if (lesson.Status != LessonStatus.Published)
        {
            return BadRequest($"Can Not Create Meeting To This Lesson {lesson.Title}  Because it is not Published , Please publish it frist ");
        }


        var Spec = new TeacherByUserSpec(userId);
        var teacher = await _unitOfWork.Repository<TeacherProfile>().GetByIdWithSpecAsync(Spec);
        if (teacher == null || string.IsNullOrEmpty(teacher.ZoomAccessToken))
        {
            return BadRequest("Zoom account is not connected.");
        }
        var meeting = await _zoomService.CreateMeetingAsync(teacher.ZoomAccessToken, lesson);
        if (meeting == null)
        {
            return BadRequest("Failed to create Zoom meeting.");
        }
        return Ok(meeting);
    }
     

}

