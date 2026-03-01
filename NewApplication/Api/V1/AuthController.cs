using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.Entities;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Infrastructure.Logging;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.WebApi.Controllers;
using System.IdentityModel.Tokens.Jwt;

namespace NewApplication.Api.V1
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : AnonymousApiBaseController<AuthController>
    {
        private readonly IGenericLogger<AuthController> _logger;
        private readonly IAuthService _authService;
        public AuthController(IGenericLogger<AuthController> logger, IAuthService authService) :base(logger)
        {
            _logger = logger;
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginUser user)
        {
            if (String.IsNullOrEmpty(user.UserName))
            {
                return BadRequest(new { message = "Email address needs to entered" });
            }
            else if (String.IsNullOrEmpty(user.PasswordHash))
            {
                return BadRequest(new { message = "Password needs to entered" });
            }

            User loggedInUser = await _authService.Login(user.UserName, user.PasswordHash);

            if (loggedInUser != null)
            {
                return Ok(loggedInUser);
            }

            return BadRequest(new { message = "User login unsuccessful" });
        }

        // POST: auth/register
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterUser user)
        {
            if (String.IsNullOrEmpty(user.Name))
            {
                return BadRequest(new { message = "Name needs to entered" });
            }
            else if (String.IsNullOrEmpty(user.UserName))
            {
                return BadRequest(new { message = "User name needs to entered" });
            }
            else if (String.IsNullOrEmpty(user.Password))
            {
                return BadRequest(new { message = "Password needs to entered" });
            }

            //User userToRegister = new(user.UserName, user.Name, user.Password, user.Role);
            User userToRegister = new User
            {
                UserName = user.UserName,
                Name = user.Name,
                PasswordHash =user.Password,
                Role = "User",
                Phone = user.Phone,
                Email = user.Email,
                IsActive = true
            };

            User registeredUser = await _authService.Register(userToRegister);

            User loggedInUser = await _authService.Login(registeredUser.UserName, user.Password);

            if (loggedInUser != null)
            {
                return Ok(loggedInUser);
            }

            return BadRequest(new { message = "User registration unsuccessful" });
        }

        // GET: auth/test
        [Authorize(Roles = "Everyone")]
        [HttpGet]
        public IActionResult Test()
        {
            string token = Request.Headers["Authorization"];

            if (token.StartsWith("Bearer"))
            {
                token = token.Substring("Bearer ".Length).Trim();
            }
            var handler = new JwtSecurityTokenHandler();

            JwtSecurityToken jwt = handler.ReadJwtToken(token);

            var claims = new Dictionary<string, string>();

            foreach (var claim in jwt.Claims)
            {
                claims.Add(claim.Type, claim.Value);
            }

            return Ok(claims);
        }
    }

}
