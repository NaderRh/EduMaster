using Core.Enteties;
using Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class EduMasterDbContext : IdentityDbContext<AppUser>
    {
        public EduMasterDbContext(DbContextOptions<EduMasterDbContext> options) : base(options)
        {
        }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Choice> Choices { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<LessonContent> LessonContents { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<StudentAnswer> StudentAnswers { get; set; }
        public DbSet<StudentExamAttemp> StudentExamAttemps { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<TeacherProfile> TeacherProfiles { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Payment> Payments { get; set; } 
        public DbSet<TeacherAvailability> TeacherAvailabilities { get; set; }
        public DbSet<UserSession> UserSessions { get; set; }
        public DbSet<Message> Messages { get; set; }
        
        public DbSet<OtpEntry> OtpEntries { get; set; }
        public DbSet<Exam> exams { get; set; }
        public DbSet<ExamAttempt> examAttempts { get; set; }

        public DbSet<Question> questions { get; set; }

        public DbSet<StudentAnswer> studentAnswers { get; set; }

        public DbSet<AnswerOption> answerOptions { get; set; }

        public DbSet<Core.Enteties.AnswerOption> AnswerOptions { get; set; }

        public DbSet<Core.Enteties.ExamAttempt> ExamAttempts { get; set; }

        public DbSet<TeacherAvailability> teacherAvailabilities { get; set; }
        

        public DbSet<TeacherProfile> teacherProfiles { get; set; }
        
       // public DbSet<ZoomMeetingRequest> ZoomMeetingRequests { get; set; }
        public DbSet<GradeLevel> GradeLevels { get; set; }
        public DbSet<Announcement> Announcements { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


    }
}
