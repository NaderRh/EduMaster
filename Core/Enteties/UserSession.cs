using Core.Enteties;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class UserSession
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }  

      
        [Required]
        public string RefreshTokenHash { get; set; }

        
        public string? DeviceType { get; set; }
        public string? IpAddress { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }

      
        public AppUser User { get; set; }
    }
}
