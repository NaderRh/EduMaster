using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Entities;
using Core.Repository;
using Core.ServiceContract;
using Core.Specefications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

[Route("api/teacher")]
//[Authorize(Roles = "Admin")]  
public class TeacherController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly UserManager<AppUser> _userManager;
    private readonly IEmailService _emailService;
    private readonly IOtpService _otpService;
    private readonly IEmailSender _emailSender;

    public TeacherController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        UserManager<AppUser> userManager,
        IEmailService emailService,
        IOtpService otpService,
        IEmailSender emailSender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _userManager = userManager;
        _emailService = emailService;
        _otpService = otpService;
        _emailSender = emailSender;
    }

    // POST: api/teachers
    [HttpPost]
    public async Task<IActionResult> CreateTeacher([FromBody] CreateTeacherDto dto)
    {
        
        if (await _userManager.FindByEmailAsync(dto.Email) != null)
        {
            return BadRequest("This email is already in use.");
        }

        
        var user = new AppUser { UserName = dto.Email, Email = dto.Email, FullName = dto.FullName,PhoneNumber=dto.PhoneNumber };
        string randomPassword = GenerateRandomPassword();
        var identityResult = await _userManager.CreateAsync(user, randomPassword);

        if (!identityResult.Succeeded)
        {
            return BadRequest(identityResult.Errors);
        }
        await _userManager.AddToRoleAsync(user, "Teacher");

        
        var teacherProfile = new TeacherProfile
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Bio = dto.Bio,
            ExperienceYears = dto.ExperienceYears,
            Specelization = dto.Specelization,
            IsVerified = false,
            Rating = 0
        };

        await _unitOfWork.Repository<TeacherProfile>().AddAsync(teacherProfile);
        await _unitOfWork.Complete();

        
        await _otpService.SendTemporaryPasswordAsync(user.Email, dto.PhoneNumber, randomPassword);
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var confirmationlink = Url.Action(nameof(ConfirmEmail), "Account", new { userId = user.Id, token = token }, Request.Scheme);

        await _emailSender.SendEmailAsync(user.Email,
   "Welcome to EduMaster! Please Confirm Your Email",
   $"Please confirm your account by <a href='{confirmationlink}'>clicking here</a>.");
        
        teacherProfile.AppUser = user;
        var responseDto = _mapper.Map<TeacherResponseDto>(teacherProfile);

        return CreatedAtAction(nameof(GetTeacherById), new { id = responseDto.Id }, responseDto);
    }
    [AllowAnonymous]
    [HttpGet("confirm-email")]
    public async Task<IActionResult> ConfirmEmail(string userId, string token)
    {
        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            return BadRequest("Invalid email confirmation link.");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return NotFound("User not found.");

        // 🔹 فك ترميز التوكن قبل التحقق
        token = System.Web.HttpUtility.UrlDecode(token);

        var result = await _userManager.ConfirmEmailAsync(user, token);

        if (result.Succeeded)
            return Ok("Email confirmed successfully! You can now login.");

        return BadRequest("Email could not be confirmed.");
    }


    // GET: api/teachers
    [HttpGet("GetAllTeacher")]
    public async Task<IActionResult> GetAllTeachers()
    {
        var spec = new AllTeacherSpecefication();
        var teachers = await _unitOfWork.Repository<TeacherProfile>().GetAllWithSpecAsync(spec);
        var responseDto = _mapper.Map<IEnumerable<TeacherResponseDto>>(teachers);
        return Ok(responseDto);
    }

    // GET: api/teachers/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTeacherById(Guid id)
    {
        var spec = new AllTeacherSpecefication(id);
        var teacher = await _unitOfWork.Repository<TeacherProfile>().GetByIdWithSpecAsync(spec);

        if (teacher == null) return NotFound();

        var responseDto = _mapper.Map<TeacherResponseDto>(teacher);
        return Ok(responseDto);
    }

    // PUT: api/teachers/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTeacher(Guid id, [FromBody] UpdateTeacherDto dto)
    {
        var spec = new AllTeacherSpecefication(id);
        var teacherProfile = await _unitOfWork.Repository<TeacherProfile>().GetByIdWithSpecAsync(spec);

        if (teacherProfile == null) return NotFound();

       
        _mapper.Map(dto, teacherProfile);  
        _unitOfWork.Repository<TeacherProfile>().Update(teacherProfile);
        
        bool userNeedsUpdate = false;
        var user = teacherProfile.AppUser;
        if (user != null )
        {
                if (user.FullName != dto.FullName)
                {
             user.FullName = dto.FullName;
            await _userManager.UpdateAsync(user);
                }
            if (user.PhoneNumber != dto.PhoneNumber)
            {
                user.FullName = dto.FullName;
                await _userManager.UpdateAsync(user);
            }
            if (userNeedsUpdate)
            {
                await _userManager.UpdateAsync(user);
            }

        }

        await _unitOfWork.Complete();

        var responseDto = _mapper.Map<TeacherResponseDto>(teacherProfile);
        return Ok(responseDto);
    }

    // DELETE: api/teachers/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTeacher(Guid id)
    {
        var spec = new AllTeacherSpecefication(id);
        var teacherProfile = await _unitOfWork.Repository<TeacherProfile>().GetByIdWithSpecAsync(spec);

        if (teacherProfile == null) return NotFound();

        // نحتاج لحذف حساب المستخدم (AppUser) أولاً، وهو سيقوم بحذف TeacherProfile تلقائيًا إذا كانت العلاقة معدة لذلك
        // أو يمكن حذفهما بالترتيب
        var user = teacherProfile.AppUser;
        if (user != null)
        {
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest("Failed to delete the user account.");
            }
        }
        else
        {
            // إذا لم يكن هناك مستخدم مرتبط، نحذف الملف الشخصي فقط
            _unitOfWork.Repository<TeacherProfile>().Delete(teacherProfile);
            await _unitOfWork.Complete();
        }

        return NoContent();
    }

    private string GenerateRandomPassword(int length = 12)
    {
       
        const string uppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string lowercaseChars = "abcdefghijklmnopqrstuvwxyz";
        const string digitChars = "0123456789";
        const string specialChars = "!@#$%^&*()";
        const string allChars = uppercaseChars + lowercaseChars + digitChars + specialChars;

        var password = new char[length];
        var random = new Random();

       
        password[0] = uppercaseChars[random.Next(uppercaseChars.Length)];
        password[1] = lowercaseChars[random.Next(lowercaseChars.Length)];
        password[2] = digitChars[random.Next(digitChars.Length)];
        password[3] = specialChars[random.Next(specialChars.Length)];

         
        for (int i = 4; i < length; i++)
        {
            password[i] = allChars[random.Next(allChars.Length)];
        }

  
        using (var rng = new RNGCryptoServiceProvider())
        {
            var byte_array = new byte[password.Length];
            rng.GetBytes(byte_array);

            for (int i = 0; i < password.Length; i++)
            {
                int index = byte_array[i] % password.Length;
          
                char temp = password[i];
                password[i] = password[index];
                password[index] = temp;
            }
        }

        return new string(password);
    }
}