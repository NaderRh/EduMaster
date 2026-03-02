using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Entities;
using Core.Enums;
using Core.Repository;
using Core.ServiceContract;
using Core.Specefications;
using EduMaster.App.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduMaster.App.Controllers
{
    [Authorize]
    [Route("api/lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IZoomService _zoomService;

        public LessonsController(IUnitOfWork unitOfWork, IMapper mapper, IZoomService zoomService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _zoomService = zoomService;
        }

         
        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> CreateLesson([FromBody] CreateLessonDto dto)
        {
            try
            {
                var teacher = await GetCurrentUserTeacherProfileAsync();
                if (teacher == null)
                    return Unauthorized("Teacher profile not found.");

                var courseSpec = new CourseOwnershipSpec(dto.CourseId, teacher.Id);
                if (await _unitOfWork.Repository<Course>().GetByIdWithSpecAsync(courseSpec) == null)
                    return StatusCode(StatusCodes.Status403Forbidden, "You can only add lessons to your own courses.");

                var lesson = _mapper.Map<Lesson>(dto);
                lesson.Status = LessonStatus.Draft;

                await _unitOfWork.Repository<Lesson>().AddAsync(lesson);
                await _unitOfWork.Complete();

                var responseDto = _mapper.Map<LessonResponseDto>(lesson);
                return CreatedAtAction(nameof(GetLessonById), new { lessonId = responseDto.Id }, responseDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        

        
        [HttpPut("{lessonId}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> UpdateLesson(int lessonId, [FromBody] UpdateLessonDto updateDto)
        {
            var teacher = await GetCurrentUserTeacherProfileAsync();
            var spec = new LessonOwnershipSpec(lessonId, teacher.Id);
            var lesson = await _unitOfWork.Repository<Lesson>().GetByIdWithSpecAsync(spec);

            if (lesson == null) return Forbid("Lesson not found or you don't own it.");

            _mapper.Map(updateDto, lesson);
            _unitOfWork.Repository<Lesson>().Update(lesson);
            await _unitOfWork.Complete();

            return NoContent();
        }

        
        [HttpPatch("{lessonId}/publish")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> PublishLesson(int lessonId)
        {
            var teacher = await GetCurrentUserTeacherProfileAsync();
            var spec = new LessonOwnershipSpec(lessonId, teacher.Id);
            var lesson = await _unitOfWork.Repository<Lesson>().GetByIdWithSpecAsync(spec);

            if (lesson == null) return Forbid("Lesson not found or you don't own it.");
            if (lesson.Status == LessonStatus.Published) return BadRequest("Lesson is already published.");

            lesson.Status = LessonStatus.Published;
            _unitOfWork.Repository<Lesson>().Update(lesson);
            await _unitOfWork.Complete();

            return Ok(new { message = "Lesson published successfully." });
        }
        [HttpPatch("{lessonId}/Draft")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> DraftLesson(int lessonId)
        {
            var teacher = await GetCurrentUserTeacherProfileAsync();
            var spec = new LessonOwnershipSpec(lessonId, teacher.Id);
            var lesson = await _unitOfWork.Repository<Lesson>().GetByIdWithSpecAsync(spec);

            if (lesson == null) return Forbid("Lesson not found or you don't own it.");
            if (lesson.Status == LessonStatus.Draft) return BadRequest("Lesson is already Drafted.");

            lesson.Status = LessonStatus.Draft;
            _unitOfWork.Repository<Lesson>().Update(lesson);
            await _unitOfWork.Complete();

            return Ok(new { message = "Lesson Drafted successfully." });
        }

        
        [HttpPatch("{lessonId}/recording")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> AddRecording(int lessonId, [FromBody] AddRecordingDto dto)
        {
            var teacher = await GetCurrentUserTeacherProfileAsync();
            var spec = new LessonOwnershipSpec(lessonId, teacher.Id);
            var lesson = await _unitOfWork.Repository<Lesson>().GetByIdWithSpecAsync(spec);

            if (lesson == null) return Forbid("Lesson not found or you don't own it.");

            lesson.RecordingUrl = dto.RecordingUrl;
            _unitOfWork.Repository<Lesson>().Update(lesson);
            await _unitOfWork.Complete();

            return Ok(new { message = "Recording URL added successfully." });
        }
        [HttpGet("my-lessons")]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult<IEnumerable<LessonResponseDto>>> GetMyLessons()
        {
            var teacher = await GetCurrentUserTeacherProfileAsync();
            if (teacher == null) return Unauthorized();

            
            var spec = new LessonByTeacherIdSpec(teacher.Id);
            var lessons = await _unitOfWork.Repository<Lesson>().GetAllWithSpecAsync(spec);

            var lessonDtos = _mapper.Map<IEnumerable<LessonResponseDto>>(lessons);
            return Ok(lessonDtos);
        }
        
        [HttpGet("/api/courses/{courseId}/lessons")]
        [AllowAnonymous]  
        public async Task<ActionResult<IEnumerable<LessonResponseDto>>> GetLessonsForCourse(int courseId)
        {
           
            var spec = new PublishedLessonsByCourseIdSpec(courseId);
            var lessons = await _unitOfWork.Repository<Lesson>().GetAllWithSpecAsync(spec);

            var lessonDtos = _mapper.Map<IEnumerable<LessonResponseDto>>(lessons);
            return Ok(lessonDtos);
        }


        
        [HttpDelete("{lessonId}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> DeleteLesson(int lessonId)
        {
            var teacher = await GetCurrentUserTeacherProfileAsync();
            var spec = new LessonOwnershipSpec(lessonId, teacher.Id);
            var lesson = await _unitOfWork.Repository<Lesson>().GetByIdWithSpecAsync(spec);

            if (lesson == null) return Forbid("Lesson not found or you don't own it.");

            _unitOfWork.Repository<Lesson>().Delete(lesson);
            await _unitOfWork.Complete();

            return NoContent();
        }

      
        [HttpGet("{lessonId}", Name = "GetLessonById")]
        [AllowAnonymous] 
        public async Task<ActionResult<LessonResponseDto>> GetLessonById(int lessonId)
        {
            var spec = new LessonSpec(lessonId); 
            var lesson = await _unitOfWork.Repository<Lesson>().GetByIdWithSpecAsync(spec);
            if (lesson == null) return NotFound("Lesson not found.");

            if (!User.IsInRole("Teacher") && lesson.Status != LessonStatus.Published)
            {
                return NotFound("Lesson not found or not published yet.");
            }

            var responseDto = _mapper.Map<LessonResponseDto>(lesson);
            return Ok(responseDto);
        }
       
        private async Task<TeacherProfile?> GetCurrentUserTeacherProfileAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return null;
            var spec = new TeacherByUserSpec(userId);
            return await _unitOfWork.Repository<TeacherProfile>().GetByIdWithSpecAsync(spec);
        }
    }
}