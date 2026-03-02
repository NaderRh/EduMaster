using AutoMapper;
using Core.Enteties;
using Core.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System;
using Core.Dto;
using Core.Specefications;

[Authorize(Roles = "Teacher")]
[Route("api/teacher/availability")]  
[ApiController]
public class TeacherAvailabilityController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TeacherAvailabilityController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // GET: api/teacher/availability
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AvailablitySlotDto>>> GetMyAvailability()
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        if (teacher == null) return NotFound("Teacher profile not found.");

        var spec = new AvailabilitySpecefication(teacher.Id);
        var availabilitySlots = await _unitOfWork.Repository<TeacherAvailability>().GetAllWithSpecAsync(spec);

        var responseDto = _mapper.Map<IEnumerable<AvailablitySlotDto>>(availabilitySlots);
        return Ok(responseDto);
    }

    // POST: api/teacher/availability
    [HttpPost]
    public async Task<IActionResult> SetAvailability([FromBody] SetAvailabilityDto availabilityDto)
    {
        var teacher = await GetCurrentUserTeacherProfileAsync();
        if (teacher == null) return NotFound("Teacher profile not found.");

        //   جلب وحذف كل المواعيد القديمة للمدرس
        var oldAvailabilitySpec = new AvailabilitySpecefication(teacher.Id);
        var oldSlots = await _unitOfWork.Repository<TeacherAvailability>().GetAllWithSpecAsync(oldAvailabilitySpec);
        foreach (var slot in oldSlots)
        {
            _unitOfWork.Repository<TeacherAvailability>().Delete(slot);
        }

        //  إضافة المواعيد الجديدة
        if (availabilityDto.Slots != null && availabilityDto.Slots.Any())
        {
            foreach (var slotDto in availabilityDto.Slots)
            {
                var newSlot = _mapper.Map<TeacherAvailability>(slotDto);
                newSlot.TeacherId = teacher.Id;
                await _unitOfWork.Repository<TeacherAvailability>().AddAsync(newSlot);
            }
        }

         
        await _unitOfWork.Complete();  

        return Ok(new { message = "Availability updated successfully." });
    }

   
    private async Task<TeacherProfile> GetCurrentUserTeacherProfileAsync()
    {
        var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(appUserId)) return null;
        var spec = new TeacherByAppUserIdSpecification(appUserId);
        return await _unitOfWork.Repository<TeacherProfile>().FristOrDefaultAsync(spec);
    }

}