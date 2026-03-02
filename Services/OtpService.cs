

 
using Core.Entities;
using Core.Repository;
using Core.ServiceContract;
using Core.Specefications;
 
using Microsoft.AspNetCore.Identity;
using RepositoryProject.Repository;
 
 

public class OtpService : IOtpService
{
    private readonly IGenericRepository<AppUser> _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailSender _emailSender;
    private readonly UserManager<AppUser> _userManager;

    public OtpService(
        IGenericRepository<AppUser> userRepository,
      IUnitOfWork unitOfWork,
        IEmailSender emailSender,
        UserManager<AppUser> userManager)
    {
        _userRepository = userRepository;
       _unitOfWork = unitOfWork;
        
        _emailSender = emailSender;
        _userManager = userManager;
    }

    // إنشاء OTP وإرساله على البريد
    public async Task GenerateOtpAsync(string userId)
    {
        // جلب المستخدم
        var userSpec = new UserByIdSpec(userId);
        var user = await _userRepository.GetByIdWithSpecAsync(userSpec);

        if (user == null)
            throw new Exception("User not found.");

        // إنشاء OTP عشوائي صالح لمدة 5 دقائق
        var otp = new OtpEntry
        {
            UserId = userId,
            Code = new Random().Next(100000, 999999).ToString(),
            Expiry = DateTime.UtcNow.AddMinutes(5)
        };

        await _unitOfWork.Repository<OtpEntry>().AddAsync(otp);
        await _unitOfWork.Complete();

        // إرسال OTP على البريد
        var subject = "رمز التحقق OTP لتغيير معلومات الحساب";
        var body = $"رمز التحقق الخاص بك هو: <b>{otp.Code}</b>. صالح لمدة 5 دقائق.";
        await _emailSender.SendEmailAsync(user.Email, subject, body);
    }

    public async Task ResetEmailAsync(string userId, string code, string newEmail)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new Exception("User not found.");

        // التحقق من أن الإيميل الجديد غير مستخدم بالفعل
        var existingUser = await _userManager.FindByEmailAsync(newEmail);
        if (existingUser != null)
            throw new Exception("This email is already in use.");

        // التحقق من صحة OTP
        var otpSpec = new Specefication<OtpEntry>(o => o.UserId == userId && o.Code == code && o.Expiry > DateTime.UtcNow);
        var otp = await _unitOfWork.Repository<OtpEntry>().GetByIdWithSpecAsync(otpSpec);
        if (otp == null)
            throw new Exception("OTP غير صالح أو منتهي.");

        // استخدام UserManager لتغيير الإيميل بطريقة آمنة
        var token = await _userManager.GenerateChangeEmailTokenAsync(user, newEmail);
        var result = await _userManager.ChangeEmailAsync(user, newEmail, token);

        if (!result.Succeeded)
            throw new Exception("فشل تغيير البريد الإلكتروني: " + string.Join(", ", result.Errors.Select(e => e.Description)));

        // تحديث UserName ليعكس الإيميل الجديد (اختياري)
        await _userManager.SetUserNameAsync(user, newEmail.Split('@')[0] + new Random().Next(100, 999));

        // حذف OTP بعد الاستخدام
        _unitOfWork.Repository<OtpEntry>().Delete(otp);
        await _unitOfWork.Complete();
    }

    // تغيير كلمة المرور بعد التحقق من OTP
    public async Task ResetPasswordAsync(string userId, string otpCode, string newPassword)
    {
        var user = await _userRepository.GetByIdWithSpecAsync(new UserByIdSpec(userId));
        if (user == null)
            throw new Exception("User not found.");

        var otp = await _unitOfWork.Repository<OtpEntry>().GetByIdWithSpecAsync(new Specefication<OtpEntry>(
            o => o.UserId == userId && o.Code == otpCode && o.Expiry > DateTime.UtcNow));

        if (otp == null)
            throw new Exception("OTP غير صالح أو منتهي.");

        // تغيير كلمة المرور باستخدام UserManager
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

        if (!result.Succeeded)
            throw new Exception("فشل تغيير كلمة المرور: " + string.Join(", ", result.Errors.Select(e => e.Description)));

        // حذف OTP بعد الاستخدام
        _unitOfWork.Repository<OtpEntry>().Delete(otp);
        await _unitOfWork.Complete();
    }

    // تغيير رقم الهاتف بعد التحقق من OTP
    public async Task ResetPhoneAsync(string userId, string otpCode, string newPhoneNumber)
    {
        var user = await _userRepository.GetByIdWithSpecAsync(new UserByIdSpec(userId));
        if (user == null)
            throw new Exception("User not found.");

        var otp = await _unitOfWork.Repository<OtpEntry>().GetByIdWithSpecAsync(new Specefication<OtpEntry>(
            o => o.UserId == userId && o.Code == otpCode && o.Expiry > DateTime.UtcNow));

        if (otp == null)
            throw new Exception("OTP غير صالح أو منتهي.");

        // تحديث رقم الهاتف
        user.PhoneNumber = newPhoneNumber;
        await _unitOfWork.Complete();

        // حذف OTP بعد الاستخدام
        _unitOfWork.Repository<OtpEntry>().Delete(otp);
        await _unitOfWork.Complete();
    }
    public async Task SendTemporaryPasswordAsync(string email, string phone, string tempPassword)
    {
         
        var subject = "بيانات الدخول إلى المنصة التعليمية";
        var message =  $@"
<div dir='rtl' style='font-family: Arial, sans-serif; text-align: right; color: #333; padding: 20px; border: 1px solid #eee; border-radius: 10px; max-width: 600px; margin: auto;'>
    <h2 style='color: #0056b3;'>مرحباً بك في المنصة التعليمية 👋</h2>
    <p style='font-size: 16px;'>تم إنشاء حسابك بنجاح. يمكنك الآن تسجيل الدخول باستخدام البيانات التالية:</p>
    
    <div style='background-color: #f7f7f7; padding: 15px; border-radius: 8px; margin-top: 20px;'>
        <p style='font-size: 16px; margin: 10px 0;'>
            <strong>✉️ البريد الإلكتروني:</strong>
            <span style='color: #0056b3; font-weight: bold;'>{email}</span>
        </p>
        <p style='font-size: 16px; margin: 10px 0;'>
            <strong>📱 رقم الهاتف (اسم المستخدم):</strong>
            <span style='color: #0056b3; font-weight: bold;'>{phone}</span>
        </p>
        <p style='font-size: 16px; margin: 10px 0;'>
            <strong>🔑 كلمة المرور المؤقتة:</strong>
            <span style='color: #d9534f; font-weight: bold; font-size: 18px; user-select: all;'>{tempPassword}</span>
        </p>
    </div>

    <p style='margin-top: 25px; font-size: 14px; color: #777;'>
        <strong>ملاحظة هامة:</strong> لأمان حسابك، يُرجى تغيير كلمة المرور هذه فور تسجيل دخولك لأول مرة.
    </p>

    <p style='margin-top: 30px; font-size: 12px; color: #aaa;'>
        &copy; 2025 المنصة التعليمية. جميع الحقوق محفوظة.
    </p>
</div>
";

        await _emailSender.SendEmailAsync(email, subject, message);
    }
}