using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NewApplication.Models.Entities;
using NewApplication.Repository;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Infrastructure.DbContexts;
using StudyConfigurationWizard.Infrastructure.Logging;
using StudyConfigurationWizard.Infrastructure.Utilities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NewApplication.Service
{
    public class AuthService:DbRepository, IAuthService,IURepository
    {
        //private readonly ApplicationDbContext _dbContext;
        private readonly IConfiguration _configuration;
        private readonly IGenericLogger<AuthService> _genericLogger;
        public AuthService(
            IConfiguration configuration,
            IDbContextFactory dbContextFactory,
            IConnectionStringResolver connectionStringResolver, IGenericLogger<AuthService> genericLogger)
            : base(dbContextFactory, connectionStringResolver, "AllInOneServices")
        {
            _configuration = configuration;
            _genericLogger = genericLogger;
        }



        public async Task<User> Login(string email, string password)
        {
            User? user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserName == email);

            if (user == null || BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) == false)
            {
                return null; //returning null intentionally to show that login was unsuccessful
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            // var key = Encoding.ASCII.GetBytes(_configuration["JWT:SecretKey"]);
            var key = Encoding.UTF8.GetBytes(_configuration["JWT:SecretKey"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier,user.Uid.ToString()),
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.GivenName, user.Name),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                IssuedAt = DateTime.UtcNow,
                Issuer = _configuration["JWT:Issuer"],
                Audience = _configuration["JWT:Audience"],
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            };
            _genericLogger.LogInformation("GEN KEY: " + _configuration["JWT:SecretKey"]);
            var token = tokenHandler.CreateToken(tokenDescriptor);
            user.Token = tokenHandler.WriteToken(token);
            user.IsActive = true;
            await _dbContext.SaveChangesAsync();
            return user;
        }


        public async Task<User> Register(User user)
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            return user;
        }
    }
}
