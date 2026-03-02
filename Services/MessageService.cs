using Core.Dto;
using Core.Entities;
using Core.Repository;
using Core.ServiceContract;
using Microsoft.EntityFrameworkCore;
using Repository;
using RepositoryProject;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class MessageService : IMessageService
    {

        private readonly EduMasterDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IUnitOfWork _unitOfWork;

        public MessageService(EduMasterDbContext context, IEmailService emailService,IUnitOfWork unitOfWork)
        {
            _context = context;
            _emailService = emailService;
           _unitOfWork = unitOfWork;
        }

        public async Task SendMessageAsync(SendMessageToStudentDto messageDto)
        {
            // 1- إنشاء الرسالة
            var message = new Message
            {
                Title = messageDto.Title,
                Body = messageDto.Body,
                MessageType = messageDto.MessageType,
                SentDate = DateTime.Now,
                IsSent = false,
                TeacherId = messageDto.CenterId,
              //  TeacherId = messageDto.TeacherId
            };

            // 2- ربط الطلاب
            var students = await _context.Students
                .Where(s => messageDto.StudentIds.Contains(s.Id.ToString()))
                .ToListAsync();

            message.Students = students;

           await _unitOfWork.Repository<Message>().AddAsync(message);
            await _unitOfWork.Complete();

            // 3- إرسال إيميلات للطلاب
            foreach (var student in students)
            {
                if (!string.IsNullOrEmpty(student.User.Email))
                {
                    await _emailService.SendEmailAsync(student.User.Email, messageDto.Title, messageDto.Body);
                }
            }

            // 4- تحديث حالة الإرسال
            message.IsSent = true;
            await _unitOfWork.Complete();
        }
    }
}
