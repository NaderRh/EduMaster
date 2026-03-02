// الملف: EduMaster.App/Controllers/AvailabilityOverridesController.cs

using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Repository;
using Core.Specefications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


//الكنتروللر ده لاي مدرس حابب ياخد اجازة فيحدد انه  مش متاح في يوم معين من خلال الكنتروللر ده

[Route("api/teacher/availability/overrides")]
[ApiController]
[Authorize(Roles = "Teacher")]
public class AvailabilityOverridesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AvailabilityOverridesController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    
    // جلب كل الاستثناءات (المواعيد الخاصة) لشهر معين لعرضها على التقويم
    
    [HttpGet("GetOverrideForMonth")]
    public async Task<ActionResult<IEnumerable<AvailablitySlotDto>>> GetOverridesForMonth([FromQuery] int year, [FromQuery] int month)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        if (teacher == null) return Unauthorized("Teacher profile not found.");

        var spec = new AvailabilityOverrideSpecification(teacher.Id, year, month);
        var overrides = await _unitOfWork.Repository<AvailabilityOverride>().GetAllWithSpecAsync(spec);

        return Ok(_mapper.Map<IEnumerable<AvailabilitySlotDto>>(overrides));
    }

   
    // تحديد أو تحديث المواعيد المتاحة ليوم معين.
    // سيقوم بحذف كل المواعيد القديمة لهذا اليوم وإضافة الجديدة.
     
    [HttpPost]
    public async Task<IActionResult> SetOverridesForDate(SetAvailabilityOverrideDto overrideDto)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        if (teacher == null) return Unauthorized("Teacher profile not found.");

         
        var deleteSpec = new AvailabilityOverrideSpecification(teacher.Id, overrideDto.Date.Year,overrideDto.Date.Month);
        var oldOverrides = await _unitOfWork.Repository<AvailabilityOverride>().GetAllWithSpecAsync(deleteSpec);
        foreach (var item in oldOverrides)
        {
            _unitOfWork.Repository<AvailabilityOverride>().Delete(item);
        }

        
        if (overrideDto.Slots != null && overrideDto.Slots.Any())
        {
            foreach (var slotDto in overrideDto.Slots)
            {
                var newOverride = new AvailabilityOverride
                {
                    TeacherId = teacher.Id,
                    Date = overrideDto.Date,
                    StartTime = slotDto.StartTime,
                    EndTime = slotDto.EndTime
                };
                await _unitOfWork.Repository<AvailabilityOverride>().AddAsync(newOverride);
            }
        }

        await _unitOfWork.Complete();
        return Ok(new { message = $"Availability for {overrideDto.Date:yyyy-MM-dd} has been updated." });
    }
    
    [HttpGet("MyAvailabilities")]
    public async Task<ActionResult<IEnumerable<AvailablitySlotDto>>> GetAvailability()
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        if (teacher == null) return Unauthorized("Teacher profile not found.");

        var spec = new AvailabilitySpecefication(teacher.Id);
        var slots = await _unitOfWork.Repository<TeacherAvailability>().GetAllWithSpecAsync(spec);

        return Ok(_mapper.Map<IEnumerable<AvailablitySlotDto>>(slots));
    }

    
    private async Task<TeacherProfile> GetCurrentUserTeacherProfileAsync()
    {
        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(appUserId)) return null;
        var spec = new TeacherByAppUserIdSpecification(appUserId);
        return await _unitOfWork.Repository<TeacherProfile>().FristOrDefaultAsync(spec);
    }

}