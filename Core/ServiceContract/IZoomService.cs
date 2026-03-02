using Core.Enteties;
using EducationalPlatform.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Repository
{
   public interface IZoomService
    {
        Task<ZoomTokenResponse>GetAccessTokenAsync(string code,string redirectUri);
        Task<ZoomMeetingResponse> CreateMeetingAsync(string accessToken,Lesson lesson);
    }
}
