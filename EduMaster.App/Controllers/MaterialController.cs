using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Entities;
using Core.Enums;
using Core.Repository;
using Core.ServiceContract;
using Core.Specefications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;
using MimeTypes;

[Authorize]
[Route("api/lessons/{lessonId}/materials")]
[ApiController]
public class MaterialsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public MaterialsController(IUnitOfWork unitOfWork, IMapper mapper, IWebHostEnvironment webHostEnvironment)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _webHostEnvironment = webHostEnvironment;
    }

    

    [HttpPost("Upload/Material")]
    [Authorize(Roles = "Teacher")]
    public async Task<ActionResult<MaterialResponseDto>> UploadMaterial(int lessonId, [FromForm] UploadMaterialDto dto)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        if (teacher == null) return Unauthorized();

        var lessonSpec = new LessonOwnershipSpec(lessonId, teacher.Id);
        var lesson = await _unitOfWork.Repository<Lesson>().GetByIdWithSpecAsync(lessonSpec);
        if (lesson == null)
            return Forbid("Lesson not found or you are not the owner.");

        
        var contentPath = _webHostEnvironment.ContentRootPath;
        var path = Path.Combine(contentPath, "Uploads", $"lessons/{lessonId}");
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);

        var ext = Path.GetExtension(dto.File.FileName);
        var fileName = $"{Guid.NewGuid().ToString()}{ext}";
        var fullPath = Path.Combine(path, fileName);
        var relativePath = Path.Combine("Uploads", $"lessons/{lessonId}", fileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await dto.File.CopyToAsync(stream);
        }
        var extens=Path.GetExtension(dto.File.FileName);

        var material = new LessonContent
        {
            Title = Path.GetFileNameWithoutExtension(dto.File.FileName),
            LessonId = lessonId,
            FilePath = relativePath,
            FileName = fileName,
            ContentType = GetContentTypeFromExtension(extens)
        };

        await _unitOfWork.Repository<LessonContent>().AddAsync(material);
        await _unitOfWork.Complete();

        return Ok(_mapper.Map<MaterialResponseDto>(material));
    }

    [HttpPut("Update/{materialId}")]
    [Authorize(Roles = "Teacher")]
    public async Task<ActionResult<MaterialResponseDto>> UpdateMaterial(int lessonId, int materialId, [FromBody] UpdateMaterialDto dto)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        if (teacher == null) return Unauthorized();

        var lessonSpec = new LessonOwnershipSpec(lessonId, teacher.Id);
        if (await _unitOfWork.Repository<Lesson>().GetByIdWithSpecAsync(lessonSpec) == null)
            return Forbid("You do not have permission to modify this lesson's materials.");

        var material = await _unitOfWork.Repository<LessonContent>().GetByIdAsync(materialId);
        if (material == null || material.LessonId != lessonId)
            return NotFound("Material not found in this lesson.");

        material.Title = dto.Title;
        _unitOfWork.Repository<LessonContent>().Update(material);
        await _unitOfWork.Complete();

        return Ok(_mapper.Map<MaterialResponseDto>(material));
    }

    [HttpDelete("Delete/{materialId}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> DeleteMaterial(int lessonId, int materialId)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        if (teacher == null) return Unauthorized();

        var lessonSpec = new LessonOwnershipSpec(lessonId, teacher.Id);
        if (await _unitOfWork.Repository<Lesson>().GetByIdWithSpecAsync(lessonSpec) == null)
            return Forbid("You do not have permission to delete this material.");
        var material = await _unitOfWork.Repository<LessonContent>().GetByIdAsync(materialId);
        if (material == null || material.LessonId != lessonId)
            return NotFound("Material not found.");

        
        var fullPath = Path.Combine(_webHostEnvironment.ContentRootPath, material.FilePath);
        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }

        _unitOfWork.Repository<LessonContent>().Delete(material);
        await _unitOfWork.Complete();

        return NoContent();
    }

    

    [HttpGet("Material/Lesson/GetAll")]
    [Authorize(Roles = "Student,Teacher")]
    public async Task<ActionResult<IEnumerable<MaterialResponseDto>>> GetMaterialsForLesson(int lessonId)
    {
        var lesson = await _unitOfWork.Repository<Lesson>().GetByIdAsync(lessonId);
        if (lesson == null) return NotFound("Lesson not found.");

        if (User.IsInRole("Student"))
        {
            var student = await GetCurrentUserStudentProfileAsync();
            if (student == null || !await IsStudentAuthorizedForLesson(student.Id, lessonId))
                return Forbid("You are not authorized to view materials for this lesson.");
        }

        var spec = new MaterialByLessonIdSpec(lessonId);
        var materials = await _unitOfWork.Repository<LessonContent>().GetAllWithSpecAsync(spec);

        return Ok(_mapper.Map<IEnumerable<MaterialResponseDto>>(materials));
    }

    [HttpGet("{materialId}/download")]
    [Authorize(Roles = "Student,Teacher")]
    public async Task<IActionResult> DownloadMaterial(int lessonId, int materialId)
    {
        var material = await _unitOfWork.Repository<LessonContent>().GetByIdAsync(materialId);
        if (material == null || material.LessonId != lessonId)
            return NotFound("Material not found in this lesson.");

        if (User.IsInRole("Student"))
        {
            var student = await GetCurrentUserStudentProfileAsync();
            if (student == null || !await IsStudentAuthorizedForLesson(student.Id, lessonId))
                return Forbid("You are not authorized to download this material.");
        }

        var fullPath = Path.Combine(_webHostEnvironment.ContentRootPath, material.FilePath);
        if (!System.IO.File.Exists(fullPath))
            return NotFound("File not found on the server.");

        var memory = new MemoryStream();
        using (var stream = new FileStream(fullPath, FileMode.Open))
        {
            await stream.CopyToAsync(memory);
        }
        memory.Position = 0;

        return File(memory, "application/octet-stream", material.FileName);
    }

   

    private async Task<TeacherProfile?> GetCurrentUserTeacherProfileAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return null;
        var spec = new TeacherByUserSpec(userId);
        return await _unitOfWork.Repository<TeacherProfile>().GetByIdWithSpecAsync(spec);
    }

    private async Task<Student?> GetCurrentUserStudentProfileAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return null;
        var spec = new StudentByUserIdSpec(userId);
        return await _unitOfWork.Repository<Student>().GetByIdWithSpecAsync(spec);
    }

    private async Task<bool> IsStudentAuthorizedForLesson(Guid studentId, int lessonId)
    {
        var lesson = await _unitOfWork.Repository<Lesson>().GetByIdAsync(lessonId);
        if (lesson == null) return false;

        var enrollmentSpec = new EnrollmentByStudentAndCourseSpec(studentId, lesson.CourseId);
        if (await _unitOfWork.Repository<Enrollment>().GetByIdWithSpecAsync(enrollmentSpec) != null) return true;

        var bookingSpec = new BookingByStudentAndLessonSpec(studentId, lessonId);
        if (await _unitOfWork.Repository<Booking>().GetByIdWithSpecAsync(bookingSpec) != null) return true;

        return false;
    }
    private ContentType GetContentTypeFromExtension(string extension)
    {
        if (string.IsNullOrEmpty(extension))
        {
            return ContentType.Other;
        }

        
        string mimeType = MimeTypeMap.GetMimeType(extension);

         
        if (mimeType.StartsWith("video/"))
        {
            return ContentType.Video;
        }
        if (mimeType.StartsWith("audio/"))
        {
            return ContentType.Audio;
        }
        if (mimeType.StartsWith("image/"))
        {
            return ContentType.Image;
        }
        if (mimeType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase))
        {
            return ContentType.PDF;
        }
        // يشمل Word, Excel, PowerPoint
        if (mimeType.StartsWith("application/vnd.openxmlformats-officedocument") ||
            mimeType.StartsWith("application/msword") ||
            mimeType.StartsWith("application/vnd.ms-excel") ||
            mimeType.StartsWith("application/vnd.ms-powerpoint"))
        {
            return ContentType.Document; // يمكن تبسيطه وتصنيفه كمستند
        }
        if (mimeType.StartsWith("application/zip") || mimeType.StartsWith("application/x-rar-compressed"))
        {
            return ContentType.Archive;
        }

        // إذا لم يكن أيًا مما سبق، فهو نوع آخر
        return ContentType.Other;
    }
}