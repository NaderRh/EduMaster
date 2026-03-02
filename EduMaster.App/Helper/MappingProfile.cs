using AutoMapper;
using Core.Dto;
using Core.Enteties;
using Core.Entities;
using Core.Specefications;
using EducationalPlatform.DTO;
using EduMaster.App.Dto;
using Services.ServiceDto;

namespace EduMaster.App.Helper
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<RegisterDTO, AppUser>()
              .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
              .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName));
            CreateMap<Student, UserDto>();
            //  .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName)).ReverseMap();
            CreateMap<AppUser, UserDto>().ReverseMap();
            //  .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))

            CreateMap<LoginDTO,AppUser>().ReverseMap();

            
            CreateMap<CreateCourseDto, Course>();
            CreateMap<UpdateCourseDto, Course>();
            CreateMap<Course, CourseResponseDto>().ForMember(P=>P.TeacherName,C=>C.MapFrom(O=>O.Teacher.AppUser.FullName));

           
            CreateMap<CreateLessonDto, Lesson>();
            CreateMap<UpdateLessonDto, Lesson>();
            CreateMap<Lesson, LessonResponseDto>();
            CreateMap<TeacherProfile, teacherdto>().ReverseMap();
            CreateMap<Exam, ExamAttempt>();
            CreateMap<Exam, ExamForStudentDto>().ReverseMap();
            CreateMap<Exam, ExamResultDto>().ReverseMap();

            CreateMap<Question, QuestionForStudentDto>().ReverseMap();
            CreateMap<Question, QuestionResultDto>().ReverseMap();
            CreateMap<ExamAttempt, ExamResultDto>().ReverseMap();
            CreateMap<ExamAttempt, ExamForStudentDto>().ReverseMap();

            CreateMap<ExamAttempt,ExamAttemptDto>().ForMember(P=>P.ExamTitle,opt=>opt.MapFrom(src=>src.Exam.Title)).ForMember(P => P.StudentName, opt => opt.MapFrom(src =>src.Student.User.FullName)).ReverseMap();
            CreateMap<CreateExamDto, Exam>();
            CreateMap<CreateQuestionDto, Question>();
            CreateMap<CreateOptionsDto, AnswerOption>();
            CreateMap<Question, QuestionResponseDto>();
            CreateMap<AnswerOption, AnswerOptionDto>();
            CreateMap<Exam, ExamDetailsResponseDto>() 
                 .ForMember(P => P.TeacherName, o => o.MapFrom(i => i.Teacher.AppUser.FullName))
                 .ForMember(P => P.CourseName, o => o.MapFrom(i => i.Course.Title));
            CreateMap<LessonContent, MaterialResponseDto>().ForMember(P => P.FileName, o => o.MapFrom(i => i.FileName))
                .ForMember(P => P.ContentType, o => o.MapFrom(i => i.ContentType));
                 




            CreateMap<Exam, ExamForTeacherDto>();
            
            CreateMap<Question, QuestionForTeacherDto>();
           

            
            CreateMap<StudentAnswerDto, StudentAnswer>();

           
            CreateMap<CreateExamDto, Exam>();
            CreateMap<CreateQuestionDto, Question>();
            CreateMap<CreateOptionsDto, AnswerOption>();


            
            CreateMap<ExamAttempt, ExamResultDto>()
                .ForMember(dest => dest.ExamTitle, opt => opt.MapFrom(src => src.Exam.Title))
                .ForMember(dest => dest.TotalMarkss, opt => opt.MapFrom(src => src.Exam.TotalMarks))
                .ForMember(dest => dest.SubmittedAt, opt => opt.MapFrom(src => src.EndTime));

            
            CreateMap<ExamAttempt, StudentAttemptDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src =>
                    
                    src.Student != null ? src.Student.User.FullName : "Student Name Not Available"))
                .ForMember(dest => dest.SubmittedAt, opt => opt.MapFrom(src => src.EndTime));
            CreateMap<ExamAttempt, StudentAttemptsSummaryDto>()
          .ForMember(d => d.StudentName, o => o.MapFrom(s =>s.Student.User.FullName))
          .ForMember(d => d.SubmittedAt, o => o.MapFrom(s => s.EndTime));

            CreateMap<Exam, TeacherExamSummaryDto>()
                .ForMember(d => d.ExamId, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.ExamTitle, o => o.MapFrom(s => s.Title))
                .ForMember(d => d.CourseTitle, o => o.MapFrom(s => s.Course != null ? s.Course.Title : null))
                .ForMember(d => d.NumberOfAttempts, o => o.MapFrom(s => s.Attempts.Count))
                .ForMember(d => d.AvgScore, o => o.MapFrom(s =>
                    s.Attempts.Any(a => a.Score.HasValue)
                    ? s.Attempts.Where(a => a.Score.HasValue).Average(a => a.Score.Value)
                    : 0));
            CreateMap<Exam, ExamForStudentDto>().ForMember(P=>P.ExamId,src=>src.MapFrom(dest=>dest.Id)).ForMember(P => P.AttemptId, src => src.Ignore()).ForMember(P => P.Question, src => src.MapFrom(dest => dest.Questions));

            
            CreateMap<Question, QuestionForStudentDto>();

            
            CreateMap<AnswerOption, AnswerOptionDto>();

            CreateMap<CreateTeacherDto, TeacherProfile>();
            CreateMap<UpdateTeacherDto, TeacherProfile>();
            CreateMap<TeacherProfile, TeacherResponseDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.AppUser.FullName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.AppUser.Email))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.AppUser.PhoneNumber));

             
            CreateMap<AvailablitySlotDto, TeacherAvailability>();
            CreateMap<TeacherAvailability, TeacherAvailabilitySlotDto>();

            
            CreateMap<GradeLevel, GradeLevelDto>();
            CreateMap<CreateOrUpdateGradeLevelDto, GradeLevel>();
 
            CreateMap<CreateExamDto, Exam>();
            CreateMap<CreateQuestionDto, Question>();
            CreateMap<CreateOptionsDto, AnswerOption>();
            
            CreateMap<Exam, ExamDetailsResponseDto>().
                ForMember(P=>P.TeacherName,o=>o.MapFrom(c=>c.Teacher.AppUser.FullName)).
                ForMember(P=>P.CourseName,o=>o.MapFrom(c=>c.Course.Title));
            CreateMap<Exam, ExamResponseForLessonDto>().
               ForMember(P => P.TeacherName, o => o.MapFrom(c => c.Teacher.AppUser.FullName)).
               ForMember(P => P.LessonName, o => o.MapFrom(c => c.Lesson.Title));
            CreateMap<Question, QuestionResponseDto>();
            CreateMap<AnswerOption, AnswerOptionResponseDto>();
            
            CreateMap<ExamAttempt, ExamResultDto>()
                .ForMember(dest => dest.ExamTitle, opt => opt.MapFrom(src => src.Exam.Title))
                .ForMember(dest => dest.TotalMarkss, opt => opt.MapFrom(src => src.Exam.TotalMarks))
                .ForMember(dest => dest.SubmittedAt, opt => opt.MapFrom(src => src.EndTime));
            CreateMap<ExamAttempt, StudentAttemptDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.User.FullName));


             
            CreateMap<CreateLessonDto, Lesson>();
            CreateMap<UpdateLessonDto, Lesson>();
            CreateMap<CreateLessonContentDto, LessonContent>();
           CreateMap<LessonContent,LessonMaterialDto>()
                .ForMember(dest => dest.FileName, opt => opt.MapFrom(src => src.FileName))
                .ForMember(dest => dest.ContentType, opt => opt.MapFrom(src => src.ContentType.ToString()))
                .ForMember(P => P.Title, m => m.MapFrom(S => S.Title));
            CreateMap<Lesson, LessonResponseDto>()
                .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => src.StartTime.AddMinutes(src.DurationMinutes)))
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Course.Teacher.AppUser.FullName))
                .ForMember(P=>P.StartMeetingUrl,m=>m.MapFrom(S=>S.StartMeetingURL));
            CreateMap<Lesson, LessonResponseForStudents>()
              .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => src.StartTime.AddMinutes(src.DurationMinutes)))
              .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Course.Teacher.AppUser.FullName))
              .ForMember(P => P.MeetingURL, m => m.MapFrom(S => S.MeetingURL));
            CreateMap<LessonContent, LessonContentDto>();


           
            CreateMap<CreateOrUpdateReviewDto, Review>();
            CreateMap<Review, ReviewResponseDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.User.FullName))
                .ForMember(dest => dest.StudentImgUrl, opt => opt.MapFrom(src => src.Student.ImagUrl));  

            CreateMap<CreateCourseDto, Course>().ForMember(P=>P.GradeLevelId,o=>o.MapFrom(c=>c.GadeLvelId));
     
            CreateMap<Course, CourseDto>();
            CreateMap<TeacherProfile, TeacherDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.AppUser.FullName));

            CreateMap<Enrollment, MyCourseResponseDto>()
       .ForMember(dest => dest.CourseId, opt => opt.MapFrom(src => src.CourseId))
       .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Course.Title))
       .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(src => src.Course.CoverImageURL))
       .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Course.Teacher.AppUser.FullName));

             
          
            CreateMap<Enrollment, EnrolledStudentDto>()
                .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.Student.Id))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Student.User.FullName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Student.User.Email))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Student.ImagUrl))  
                .ForMember(dest => dest.EnrollmentDate, opt => opt.MapFrom(src => src.EnrollmentDate));

 
            CreateMap<Booking, BookingResponseDto>()
                .ForMember(dest => dest.BookingStatus, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.TeacherProfile.AppUser.FullName))
                 ;


           
            CreateMap<Notification, NotificationResponseDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));

            CreateMap<CreateAnnouncementDto, Announcement>();
 
            CreateMap<Announcement, AnnouncementResponseDto>()
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Course.Teacher.AppUser.FullName));

 
            CreateMap<Booking, UpComingBookingDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.User.FullName));
             
            CreateMap<Review, RecentReviewDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.User.FullName));
 
            CreateMap<Lesson, UpComingLessonDto>()
                .ForMember(dest => dest.LessonTitle, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course.Title));
 
            CreateMap<ExamAttempt, RecentExamResultDto>()
                .ForMember(dest => dest.ExamTitle, opt => opt.MapFrom(src => src.Exam.Title))
                .ForMember(dest => dest.TotalMarks, opt => opt.MapFrom(src => src.Exam.TotalMarks));

        }
    }
}
