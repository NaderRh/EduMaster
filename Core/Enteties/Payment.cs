using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Enteties
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        //  المبلغ المدفوع
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        //  تاريخ عملية الدفع
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        //  وسيلة الدفع (Visa, Meeza, Wallet, Cash, ...)
        [MaxLength(50)]
        public string PaymentMethod { get; set; }

        //  بيانات الفاتورة من فواتيرك
        public long? InvoiceId { get; set; }      // ممكن يكون null لو لسه ما اتنشأتش الفاتورة
        [MaxLength(200)]
        public string? InvoiceKey { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending / Paid / Failed / Refunded

        //  ربط الدفع بالتسجيل (Enrollment)
        public int? EnrollmentId { get; set; }
        [ForeignKey(nameof(EnrollmentId))]
        public Enrollment Enrollment { get; set; }

        

        //  الدفع الخاص بكورس كامل (اختياري)
        public int? CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Course Course { get; set; }

        //  الدفع الخاص بحصة واحدة (اختياري)
        public int? LessonId { get; set; } // ✅ كان مكتوب غلط LessoId
        public Lesson Lesson { get; set; }

        //  الطالب اللي يخصه الدفع
        public Guid StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; }

        //  بيانات إضافية للـ Webhook أو الاستجابة من فواتيرك
        [MaxLength(500)]
        public string? PaymentResponse { get; set; }

        //  حالة التأكيد داخل النظام (من Webhook مثلاً)
        public bool IsConfirmed { get; set; } = false;
    }
}
