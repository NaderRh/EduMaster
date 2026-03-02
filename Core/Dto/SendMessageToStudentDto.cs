using Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
    public class SendMessageToStudentDto
    {
        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Body is required")]
        public string Body { get; set; }

        [Required(ErrorMessage = "MessageType is required")]
        public MessageType MessageType { get; set; }

        [Required(ErrorMessage = "At least one student must be selected")]
        [MinLength(1, ErrorMessage = "Select at least one student")]
        public List<string> StudentIds { get; set; }

        //[Required(ErrorMessage = "TeacherId is required")]
        //public int TeacherId { get; set; }

        [Required(ErrorMessage = "CenterId is required")]
        public Guid CenterId { get; set; }
    }
}
