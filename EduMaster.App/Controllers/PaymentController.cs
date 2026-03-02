using Core.Enteties;
using Core.Repository;
using Core.Specefications;
using EduMaster.App.Dto;
using Fawaterak.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MimeDetective.Storage;
using Service.ServiceDto;
using System.Security.Claims;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
 //   [Authorize(Roles = "Student")]
    public class PaymentsController : ControllerBase
    {
        private readonly IFawaterakPaymentService _fawaterakService;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentsController(IFawaterakPaymentService fawaterakService, IUnitOfWork unitOfWork)
        {
            _fawaterakService = fawaterakService;
            _unitOfWork = unitOfWork;
        }

        // 🎓 الدفع لكورس كامل
        [HttpPost("enroll-course")]
        public async Task<ActionResult> EnrollCourse([FromBody] CreatePaymentDto dto)
        {
            var studentId = GetCurrentStudentId();
            var student = await _unitOfWork.Repository<Student>().GetByIdAsync(studentId);
            var course = await _unitOfWork.Repository<Course>().GetByIdAsync(dto.CourseId);

            if (student == null || course == null)
                return NotFound(new { message = "Student or Course not found." });

            var spec = new StudentAndCourseWithtSpecification(studentId, course.Id);
            var existing = await _unitOfWork.Repository<Enrollment>()
                .FristOrDefaultAsync(spec);



            if (existing != null && existing.Status == Core.Enums.EnrollmentStatus.Completed)
                return BadRequest(new { message = "Already enrolled in this course." });

            var enrollment = existing ?? new Enrollment
            {
                StudentId = studentId,
                CourseId = dto.CourseId,
                EnrollmentDate = DateTime.UtcNow,
                Status = Core.Enums.EnrollmentStatus.Pending,
                PricePaid = course.Price
            };

            if (existing == null)
                await _unitOfWork.Repository<Enrollment>().AddAsync(enrollment);

            var invoiceRequest = new EInvoiceRequestModel
            {
                PaymentMethodId = dto.PaymentMethodId,
                Currency = "EGP",
                Customer = new EInvoiceRequestModel.CustomerModel
                {
                    FirstName = student.User.FullName,
                    LastName="-",
                    Email = student.User.Email,
                    Phone = student.User.PhoneNumber,
                    CustomerId = student.Id.ToString()
                },
                CartItems = new List<EInvoiceRequestModel.CartItemModel>
                {
                    new EInvoiceRequestModel.CartItemModel
                    {
                        Name = course.Title,
                        Price = course.Price,
                        Quantity = 1
                    }
                },
                PayLoad = new EInvoiceRequestModel.InvoicePayload
                {
                    OrderId = enrollment.Id.ToString()
                },
                RedirectionUrls = new EInvoiceRequestModel.RedirectionUrlsModel
                {
                    OnSuccess = "https://yourfrontend.com/payment/success",
                    OnFailure = "https://yourfrontend.com/payment/failure",
                    OnPending = "https://yourfrontend.com/payment/pending"
                }
            };

            var paymentResponse = await _fawaterakService.GeneralPay(invoiceRequest);
            if (paymentResponse == null)
                return BadRequest(new { message = "Payment initiation failed." });

            var payment = new Payment
            {
                EnrollmentId = enrollment.Id,
                Amount = course.Price,
                PaymentMethod = dto.PaymentMethodId.ToString(),
                InvoiceId = long.Parse(paymentResponse.InvoiceId),
                InvoiceKey = paymentResponse.InvoiceKey,
                StudentId = student.Id,
                CourseId = course.Id,
                Status = "Pending"
            };

            await _unitOfWork.Repository<Payment>().AddAsync(payment);
            await _unitOfWork.Complete();

            return Ok(paymentResponse);
        }

        // 🧑‍🏫 الدفع لحصة واحدة فقط
        [HttpPost("book-lesson")]
        public async Task<IActionResult> BookLesson([FromBody] CreatePaymentDto dto)
        {
            var studentId = GetCurrentStudentId();
            var student = await _unitOfWork.Repository<Student>().GetByIdAsync(studentId);
            var lesson = await _unitOfWork.Repository<Lesson>().GetByIdAsync(dto.CourseId);

            if (student == null || lesson == null)
                return NotFound(new { message = "Student or Lesson not found." });

            if (lesson.Price == null)
                return BadRequest(new { message = "Lesson has no price set." });

            var spec = new LessonAndStudentWithSpecification(studentId, lesson.Id);
            var existing = await _unitOfWork.Repository<Enrollment>()
                .FristOrDefaultAsync(spec);

            if (existing != null && existing.Status == Core.Enums.EnrollmentStatus.Completed)
                return BadRequest(new { message = "Already booked this lesson." });

            var enrollment = existing ?? new Enrollment
            {
                StudentId = studentId,
                lessonId = dto.CourseId,
                EnrollmentDate = DateTime.UtcNow,
                Status = Core.Enums.EnrollmentStatus.Pending,
                PricePaid = lesson.Price ?? 0
            };

            if (existing == null)
                await _unitOfWork.Repository<Enrollment>().AddAsync(enrollment);

            var invoiceRequest = new EInvoiceRequestModel
            {
                PaymentMethodId = dto.PaymentMethodId,
                Currency = "EGP",
                Customer = new EInvoiceRequestModel.CustomerModel
                {
                    FirstName = student.User.FullName,
                    Email = student.User.Email,
                    LastName="-",
                    Phone = student.User.PhoneNumber,
                    CustomerId = student.Id.ToString()
                },
                CartItems = new List<EInvoiceRequestModel.CartItemModel>
                {
                    new EInvoiceRequestModel.CartItemModel
                    {
                        Name = lesson.Title,
                        Price = lesson.Price ?? 0,
                        Quantity = 1
                    }
                },
                PayLoad = new EInvoiceRequestModel.InvoicePayload
                {
                    OrderId = enrollment.Id.ToString()
                },
                RedirectionUrls = new EInvoiceRequestModel.RedirectionUrlsModel
                {
                    OnSuccess = "https://yourfrontend.com/payment/success",
                    OnFailure = "https://yourfrontend.com/payment/failure",
                    OnPending = "https://yourfrontend.com/payment/pending"
                }
            };

            var paymentResponse = await _fawaterakService.GeneralPay(invoiceRequest);
            if (paymentResponse == null)
                return BadRequest(new { message = "Payment initiation failed." });

            var payment = new Payment
            {
                EnrollmentId = enrollment.Id,
                Amount = lesson.Price ?? 0,
                PaymentMethod = dto.PaymentMethodId.ToString(),
                InvoiceId = long.Parse(paymentResponse.InvoiceId),
                InvoiceKey = paymentResponse.InvoiceKey,
                StudentId = student.Id,
                LessonId = lesson.Id,
                Status = "Pending"
            };

            await _unitOfWork.Repository<Payment>().AddAsync(payment);
            await _unitOfWork.Complete();

            return Ok(paymentResponse);
        }

        // ✅ Webhook: تأكيد الدفع الناجح (كورس أو حصة)
        [HttpPost("webhook/paid")]
        [AllowAnonymous]
        public async Task<IActionResult> WebhookPaid([FromBody] WebHookModel model)
        {
            if (!_fawaterakService.VerifyWebhook(model))
                return Unauthorized(new { message = "Invalid signature." });

            if (!int.TryParse(model.Payload.OrderId, out var enrollmentId))
                return BadRequest(new { message = "Invalid OrderId." });

            var enrollment = await _unitOfWork.Repository<Enrollment>().GetByIdAsync(enrollmentId);
            if (enrollment == null)
                return NotFound(new { message = "Enrollment not found." });
            var spec = new PaymentANdInvoiceWithSpecification(model.InvoiceId);
            var payment = (await _unitOfWork.Repository<Payment>().FristOrDefaultAsync(spec));

            if (payment == null)
                return NotFound(new { message = "Payment not found." });

            payment.Status = "Paid";
            payment.IsConfirmed = true;
            enrollment.Status = Core.Enums.EnrollmentStatus.Completed;

            _unitOfWork.Repository<Payment>().Update(payment);
            _unitOfWork.Repository<Enrollment>().Update(enrollment);
            await _unitOfWork.Complete();

            return Ok(new { message = "Payment confirmed successfully." });
        }

        // ❌ Webhook: فشل الدفع
        [HttpPost("webhook/failed")]
        [AllowAnonymous]
        public async Task<IActionResult> WebhookFailed([FromBody] CancelTransactionModel model)
        {
            if (!_fawaterakService.VerifyCancelTransaction(model))
                return Unauthorized();

            if (!long.TryParse(model.ReferenceId, out var invoiceId))
                return BadRequest(new { message = "Invalid invoice ID." });

            var spec = new PaymentANdInvoiceWithSpecification(invoiceId);
            var payment = (await _unitOfWork.Repository<Payment>().FristOrDefaultAsync(spec));

            if (payment == null)
                return NotFound(new { message = "Payment not found." });

            payment.Status = "Failed";
            _unitOfWork.Repository<Payment>().Update(payment);
            await _unitOfWork.Complete();

            return Ok(new { message = "Payment failed and updated." });
        }

        // 💳 جلب وسائل الدفع
        [HttpGet("methods")]
        public async Task<IActionResult> GetPaymentMethods()
        {
            var methods = await _fawaterakService.GetPaymentMethods();
            if (methods == null || methods.Count == 0)
                return NoContent();

            return Ok(methods);
        }

        private Guid GetCurrentStudentId()
        {
            // نحاول نجيب StudentId من الكليمز
            var studentIdClaim = User.FindFirst("StudentId")?.Value;

            if (!string.IsNullOrEmpty(studentIdClaim))
                return Guid.Parse(studentIdClaim);

            // لو مش موجود، نحاول نجيب UserId من الكليمز (fallback)
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? User.FindFirst("UserId")?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
                throw new UnauthorizedAccessException("No valid user identifier found in token.");

            // نحاول نجيب الطالب من قاعدة البيانات بناءً على UserId
            var student =  _unitOfWork.Repository<Student>().FristOrDefaultAsync(new Specefication<Student>(s => s.UserId.ToString() == userIdClaim));


            if (student == null)
                throw new UnauthorizedAccessException("Student not found for this user.");

            return student.Result.Id;
        }

    }
}
