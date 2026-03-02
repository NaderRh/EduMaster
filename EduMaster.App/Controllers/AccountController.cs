 
using Api.PL.DTO;
using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Entities;
using Core.Enums;
using Core.Repository;
using Core.ServiceContract;
using Core.Specefications;
using EducationalPlatform.DTO;
using EduMaster.App.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Repository;
using Repository.Repository;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace EducationalPlatform.Controllers
{

    public class AccountController : BaseController
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly ITokenServices _tokenServices;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly Core.ServiceContract.IEmailSender _emailSender;
        private readonly IOtpService _OtpService;
        private readonly ITokenServices _tokenService;
        private readonly IGenericRepository<UserSession> _sessionRepo;
        private readonly IConfiguration _configuration;
        private readonly EduMasterDbContext _context;
        private readonly IUnitOfWork _unitOfWork;

        public AccountController(UserManager<AppUser> userManager, IMapper mapper, ITokenServices tokenServices, SignInManager<AppUser> signInManager, Core.ServiceContract.IEmailSender emailSender, IOtpService OtpService, ITokenServices tokenService, IGenericRepository<UserSession> sessionRepo,IConfiguration configuration,EduMasterDbContext context,IUnitOfWork unitOfWork
)
        {
            _userManager = userManager;
            _mapper = mapper;
            _tokenServices = tokenServices;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _OtpService = OtpService;
            _tokenService = tokenService;
            _sessionRepo = sessionRepo;
            _configuration = configuration;
            _context = context;
            _unitOfWork = unitOfWork;
        }
        #region Register


        [HttpPost("Register")]
        public async Task<ActionResult> Register(RegisterDTO dto)
        {
            if (await _userManager.FindByEmailAsync(dto.Email) != null)
            {
                return BadRequest("This email is already registered.");
            }

            var user = new AppUser
            {
               FullName=dto.FullName,
                Email = dto.Email,
                UserName = dto.Email.Split('@')[0] + new Random().Next(100, 999),
                PhoneNumber = dto.PhoneNumber,
                Role = UserRole.Student
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            await _userManager.AddToRoleAsync(user, "Student");

            var studentProfile = new Student
            {
                UserId = user.Id,
                // -->> السطر الجديد الذي تمت إضافته <<--
                GradeLevelId = dto.GradeLevelId
            };

            await _unitOfWork.Repository<Student>().AddAsync(studentProfile);
            await _unitOfWork.Complete();

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationlink=Url.Action(nameof(ConfirmEmail),"Account",new {userId=user.Id,token=token},Request.Scheme);

            await _emailSender.SendEmailAsync(user.Email,
       "Welcome to EduMaster! Please Confirm Your Email",
       $"Please confirm your account by <a href='{confirmationlink}'>clicking here</a>.");

            return Ok("Student Registred Successfully");
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                return BadRequest("Invalid email confirmation link.");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            // تأكيد الإيميل باستخدام UserManager
            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (result.Succeeded)
            {
                // يمكنك توجيهه لصفحة نجاح في الـ Frontend
                return Ok("Email confirmed successfully! You can now login.");
            }

            return BadRequest("Email could not be confirmed.");
        }

        [HttpPost("resend-confirmation-email")]
        public async Task<IActionResult> ResendConfirmationEmail(ResendEmailConfirmationDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                // لا تخبر المستخدم إذا كان الإيميل موجودًا أم لا لأسباب أمنية
                return Ok("If an account with this email exists, a confirmation email has been sent.");
            }

            if (await _userManager.IsEmailConfirmedAsync(user))
            {
                return BadRequest("This email is already confirmed.");
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationLink = Url.Action(nameof(ConfirmEmail), "Account", new { userId = user.Id, token = token }, Request.Scheme);
            await _emailSender.SendEmailAsync(user.Email, "Confirm your email", $"Please confirm your account by <a href='{confirmationLink}'>clicking here</a>.");

            return Ok("A new confirmation email has been sent. Please check your inbox.");
        }
        #endregion




         


        #region Login


        //[HttpPost("login2")]
        //public async Task<IActionResult> Login2([FromBody] LoginDTO model)
        //{
        //    var user = await _userManager.FindByNameAsync(model.PhoneNumber);
        //    if (user is null) return Unauthorized(new { message = "User not found" });
        //    var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
        //    if (!result.Succeeded) return Unauthorized(new { message = "Invalid credentials" });
        //    var roles = await _userManager.GetRolesAsync(user);
        //    string role = roles.FirstOrDefault() ?? user.Role.ToString();
        //    var tokens = await _tokenServices.GenerateTokensAsync(user);
        //    var userDto = new UserDto
        //    {
        //       // tokens. = user.Id,

        //        Role = role,
        //        Token = tokens.AccessToken,
        //        RefreshToken = tokens.RefreshToken,

        //    };



        //    return Ok(new { user = userDto }); //refreshToken });
        //}



        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) return Unauthorized(new { message = "Invalid credentials." });

            if (!user.EmailConfirmed)
            {
                return Unauthorized(new { message = "You Must Confirm Your Email Frist before you can login." });
            }
            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                return Unauthorized(new { message = "Invalid credentials." });

            // إنشاء التوكنز
            var tokens = await _tokenService.GenerateTokensAsync(user);

            // إنشاء سجل الجلسة في قاعدة البيانات
            var session = new UserSession
            {
                UserId = user.Id,
                RefreshTokenHash = _tokenService.HashToken(tokens.RefreshToken),
                DeviceType = HttpContext.Request.Headers["User-Agent"].ToString(),
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                ExpiresAt = DateTime.UtcNow.AddDays(Convert.ToDouble(_configuration["JWT:RefreshTokenDurationInDays"]))
            };

            await _unitOfWork.Repository<UserSession>().AddAsync(session);
            await _unitOfWork.Complete();

            // ملاحظة: في تطبيقات الويب، من الأفضل إرسال الـ Refresh Token في httpOnly cookie
          //  Response.Cookies.Append("refreshToken", tokens.RefreshToken, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Strict });

            return Ok(tokens);
        }
        #endregion








        [Authorize(Roles = "Student")]
        [HttpPut("change-name")]
        public async Task<IActionResult> ChangeName([FromBody] ChangeNameDto dto)
        {
            if (string.IsNullOrEmpty(dto.NewName))
                return BadRequest("New name is required");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            user.UserName = dto.NewName;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Name changed successfully.");
        }

         

         





        #region  RefreshToken

       

        //[HttpPost("refresh-token")]
        //public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto DTo)
        //{
        //    var newAccessToken = await _tokenServices.GenerateNewAccessTokenAsync(DTo.RefreshToken);
        //    if (newAccessToken == null)
        //        return BadRequest("Invalid or expired refresh token");

        //    return Ok(new { Token = newAccessToken });
        //}


        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] TokenRequestDto dto)
        {
            var principal = _tokenService.GetPrincipalFromExpiredToken(dto.AccessToken);
            var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return BadRequest("Invalid token.");

            // البحث عن الجلسة
            var spec = new SessionsByUserIdSpec(userId);
            var userSessions = await _unitOfWork.Repository<UserSession>().GetAllWithSpecAsync(spec);

            var refreshTokenHash = _tokenService.HashToken(dto.RefreshToken);
            var session = userSessions.FirstOrDefault(s => s.RefreshTokenHash == refreshTokenHash);

            if (session == null || session.ExpiresAt <= DateTime.UtcNow)
                return BadRequest("Invalid or expired refresh token.");

            // كل شيء سليم، قم بتوليد توكنز جديدة
            var user = await _userManager.FindByIdAsync(userId);
            var newTokens = await _tokenService.GenerateTokensAsync(user);

            // تحديث سجل الجلسة بالتوكن الجديد
            session.RefreshTokenHash = _tokenService.HashToken(newTokens.RefreshToken);
            session.ExpiresAt = DateTime.UtcNow.AddDays(Convert.ToDouble(_configuration["JWT:RefreshTokenDurationInDays"]));
            _sessionRepo.Update(session);
            await _unitOfWork.Complete();

            return Ok(newTokens);
        }
        #endregion
        #region RequestOtp

       
        [HttpPost("request-otp")]
        [Authorize]
        public async Task<IActionResult> RequestOtp()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User ID not found in token.");

            try
            {
                await _OtpService.GenerateOtpAsync(userId);
                return Ok(new { Message = "تم إرسال رمز التحقق على بريدك الإلكتروني." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        } 
        #endregion
        #region Logout
        [Authorize] // يجب أن يكون المستخدم مسجلاً ليتمكن من الخروج
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] TokenRequestDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var refreshTokenHash = _tokenService.HashToken(dto.RefreshToken);

            var spec = new SessionsByUserIdSpec(userId);
            var sessions = await _unitOfWork.Repository<UserSession>().GetAllWithSpecAsync(spec);
            var session = sessions.FirstOrDefault(s => s.RefreshTokenHash == refreshTokenHash);

            if (session != null)
            {
                _unitOfWork.Repository<UserSession>().Delete(session);
                await _unitOfWork.Complete();
            }

            return Ok(new { message = "Logged out successfully." });
        }
        #endregion

        #region Password Change with OTP




        [HttpPost("reset-password")]
        [Authorize]
        public async Task<IActionResult> ResetPassword([FromBody] ChangePasswordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User ID not found in token.");

            try
            {
                await _OtpService.ResetPasswordAsync(userId, dto.OtpCode, dto.NewPassword);
                return Ok(new { Message = "تم تغيير كلمة المرور بنجاح." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Phone Change with OTP
        [HttpPost("reset-phone")]
        [Authorize]
        public async Task<IActionResult> ResetPhone([FromBody] ChangePhoneDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User ID not found in token.");

            try
            {
                await _OtpService.ResetPhoneAsync(userId, dto.OtpCode, dto.NewPhoneNumber);
                return Ok(new { Message = "تم تغيير رقم الهاتف بنجاح." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion
        // ... (داخل كلاس AccountController)

        #region Email Change with OTP
        [HttpPost("reset-email")]
        [Authorize]
        public async Task<IActionResult> ResetEmail([FromBody] ChangeEmailDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User ID not found in token.");

            try
            {
                await _OtpService.ResetEmailAsync(userId, dto.OtpCode, dto.NewEmail);
                return Ok(new { Message = "تم تغيير البريد الإلكتروني بنجاح." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region Update Name
        [HttpPut("update-name")]
        [Authorize]
        public async Task<IActionResult> UpdateName([FromBody] UpdateNameDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            // تحديث الاسم الأول واسم العائلة
           user.FullName=dto.NewName;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Name updated successfully.");
        }
        #endregion


    }

}

