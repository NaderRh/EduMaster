
using Api.PL.DTO;
using Core.Enteties;
using Core.Entities;
using Core.Repository;
using Core.Specefications;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RepositoryProject;
using System.Collections.Immutable;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
 

namespace Repository.Repository
{
    public class TokenServices : ITokenServices
    {
        private readonly IConfiguration _configuration;
        private readonly EduMasterDbContext _context;
        private readonly IGenericRepository<Student> _studentRepository;
        private readonly UserManager<AppUser> _userManager;

        public TokenServices(IConfiguration configuration, EduMasterDbContext context, IGenericRepository<Student> studentRepository,UserManager<AppUser> userManager)
        {
            _configuration = configuration;
            _context = context;
            _studentRepository = studentRepository;
            _userManager = userManager;
        }
        //public async Task<string> CreateToken(AppUser user/*, UserManager<AppUser> userManager*/)
        //{
        //    // var student = await _studentRepository.GetByIdWithSpecAsync(new StudentByIdSpec(user.Id));
        //    var student = await _context.Students.FirstOrDefaultAsync(P => P.UserId == user.Id);
        //    //Private Claims
           

        //    var claims = new List<Claim>
        //    {
        //        new Claim(ClaimTypes.NameIdentifier, user.Id),
        //    new Claim(ClaimTypes.Email, user.Email ??string.Empty),
        //     new Claim(ClaimTypes.NameIdentifier, user.Id.ToString() ?? string.Empty),
        //        new Claim(JwtRegisteredClaimNames.Jti, user.UserName ?? string.Empty),
        //        //new Claim(JwtRegisteredClaimNames.Jti, user.Id ?? string.Empty),
        //        new Claim(ClaimTypes.GivenName, user.UserName ?? string.Empty),
        //        new Claim(ClaimTypes.MobilePhone, user.PhoneNumber ?? string.Empty),
                
              
        //        new Claim(ClaimTypes.Role, user.Role.ToString() ??string.Empty),
        //        new Claim("StudentId",student?.Id.ToString() ??string.Empty)
        //    };
             
        //    if (user.CenterId.HasValue)
        //    {
        //        claims.Add(new Claim("CenterId", user.CenterId.ToString() ?? string.Empty));
        //    }
        //    var studentprofile =await _context.Students.FindAsync(user.Id);

        //    if (studentprofile!=null)
        //    {
        //        claims.Add(new Claim("StudentId",  studentprofile.Id.ToString()));
        //    }





        //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? string.Empty));
        //    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        //    //Registered Claims حاجات كلنا عارفينها مش حاجات خاصة
        //    var token = new JwtSecurityToken
        //        (
        //        claims: claims,
        //        expires: DateTime.UtcNow.AddDays(7),
        //        signingCredentials: creds,
        //        issuer: _configuration["Jwt:Issuer"],
        //        audience: _configuration["Jwt:Audience"]

        //        );
        //    return new JwtSecurityTokenHandler().WriteToken(token);
        //}

        //public async Task<(string AccessToken, string RefreshToken)> GenerateTokensAsync(AppUser user)
        //{
        //    // توليد Access Token
        //    var accessToken = await CreateToken(user);

        //    // توليد Refresh Token
        //    var refreshToken = Guid.NewGuid().ToString();
        //    var refreshTokenExpiryDays = int.Parse(_configuration.GetSection("JwtSettings")["RefreshTokenExpiryDays"] ?? "7");

        //    var refreshTokenEntity = new UserSession
        //    {
        //        RefreshTokenHash = refreshToken,
        //        UserId = user.Id,
        //        ExpiresAt = DateTime.UtcNow.AddDays(refreshTokenExpiryDays),
                
        //    };

        //    _context.RefreshTokens.Add(refreshTokenEntity);
        //    await _context.SaveChangesAsync();

        //    return (accessToken, refreshToken);
        //}

        

        //public async Task<string> GenerateNewAccessTokenAsync(string refreshToken)
        //{
        //    var token = await _context.RefreshTokens
        //        .Include(rt => rt.User)
        //        .FirstOrDefaultAsync(rt => rt.RefreshTokenHash == refreshToken);

        //    if (token == null   || token.ExpiresAt < DateTime.UtcNow)
        //        return null;

        //    return await CreateToken(token.User);
        //}


          async Task<AuthResponseDto> ITokenServices.GenerateTokensAsync(AppUser user)
        {

             
            // Access Token
            var authClaims = new List<Claim>
        {
         //   new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email ??string.Empty),
             
                new Claim(JwtRegisteredClaimNames.Jti, user.UserName ?? string.Empty),
                //new Claim(JwtRegisteredClaimNames.Jti, user.Id ?? string.Empty),
                new Claim(ClaimTypes.GivenName, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.MobilePhone, user.PhoneNumber ?? string.Empty),
               new Claim(ClaimTypes.NameIdentifier,user.Id)
                
                
                // أضف أي claims أخرى مثل StudentId أو CenterId
        };

            if (user.Student != null)
            {
                authClaims.Add(new Claim("StudentId", user.StudentId.ToString()));
            }
            var userRoles = await _userManager.GetRolesAsync(user);
            if (userRoles != null)
            {
                foreach (var role in userRoles)
                {
                    authClaims.Add(new Claim(ClaimTypes.Role, role));
                }
            }
            var teacherprofile = await _context.TeacherProfiles.FirstOrDefaultAsync(P => P.UserId == user.Id);
            if (teacherprofile !=null)
            {
                authClaims.Add(new Claim("TeacherId", teacherprofile.Id.ToString() ?? string.Empty));
            }
            var studentprofile = await _context.Students.FirstOrDefaultAsync(P=>P.UserId==user.Id);

            if (studentprofile != null)
            {
                authClaims.Add(new Claim("StudentId", studentprofile.Id.ToString()));
            }




          

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
            var accessTokenExpiration = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JWT:AccessTokenDurationInMinutes"]));

            var accessToken = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                expires: accessTokenExpiration,
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            // Refresh Token
            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var refreshTokenExpiryDays = int.Parse(_configuration.GetSection("JwtSettings")["RefreshTokenExpiryDays"] ?? "7");
            var session= new UserSession
            {
                UserId = user.Id,

                RefreshTokenHash = HashToken(refreshToken),
                ExpiresAt = DateTime.UtcNow.AddDays(refreshTokenExpiryDays),
                IpAddress = null,
                DeviceType = null
            };
             _context.UserSessions.Add(session);
            await _context.SaveChangesAsync();
            return new AuthResponseDto
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(accessToken),
                RefreshToken = refreshToken,
                AccessTokenExpiration = accessTokenExpiration
               
            };
        }

        public string HashToken(string token)
        {
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(hashBytes);
        }

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"])),
                ValidateLifetime = false // هنا لا نتحقق من عمر التوكن
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                throw new SecurityTokenException("Invalid token");

            return principal;
        }

        //For interface compatibility
        //public async Task<string> CreateToken(AppUser user, UserManager<AppUser> userManager)
        //{
        //    return await CreateToken(user, userManager, null);
        //}
    }
}
