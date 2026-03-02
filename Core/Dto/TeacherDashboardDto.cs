using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto
{
   public class TeacherDashboardDto
    {
        public int TotalCourses { get; set; }
        public int TotalUniqueStudents { get; set; }
       
        public int UpComingBookingCounts { get; set; }
        public List<UpComingBookingDto> UpComingBooking { get; set; }
        public List<RecentReviewDto> RecentReviews { get; set; }
        public decimal AverageRating { get; set; }
    }
}
