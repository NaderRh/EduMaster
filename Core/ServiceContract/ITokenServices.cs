using System.Security.Claims;
using Api.PL.DTO;
using Core.Enteties;
using Core.Entities;

namespace Core.Repository
{
    public interface ITokenServices
    {
        //Task<string> CreateToken(AppUser user/*, UserManager<AppUser> userManager*/);
        ////Task<string> CreateToken(Student user, UserManager<Student> userManager);



         Task<AuthResponseDto> GenerateTokensAsync(AppUser user); 
      public string HashToken(string token); // لتشفير  Refresh Token
       public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token); 

      // public Task<bool> ValidateRefreshTokenAsync(string refreshToken, string userId);
      // Task<string> GenerateNewAccessTokenAsync(string refreshToken); 
    
    
    }
}
