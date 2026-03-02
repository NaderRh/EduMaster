using System.ComponentModel.DataAnnotations;

namespace Api.PL.DTO
{
    public class TokenRequestDto
    {
        [Required]
        public string AccessToken { get; set; }
        [Required]
        public string RefreshToken { get; set; }
    }
}
