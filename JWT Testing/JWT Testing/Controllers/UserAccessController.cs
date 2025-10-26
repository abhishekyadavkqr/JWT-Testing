using JWT_Testing.Services.Operation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JWT_Testing.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAccessController : ControllerBase
    {

        private readonly IConfiguration _config;

        public UserAccessController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel user)
        {
            if (user.Username == "admin" && user.Password == "123") // example only
            {
                TokenService obj = new (_config);
                var token = obj.GenerateUserToken(user.Username, "abc@gmial.com");
                return Ok(new { token });
            }
            return Unauthorized();
        }
        
        [HttpPost("AdminLogin")]
        public IActionResult AdminLogin([FromBody] LoginModel user)
        {
            if (user.Username == "admin" && user.Password == "123") // example only
            {
                TokenService obj = new (_config);
                var token = obj.GenerateAdminToken(user.Username);
                return Ok(new { token });
            }
            return Unauthorized();
        }

        [Authorize(AuthenticationSchemes = "UserScheme")]
        [HttpGet("me")]
        public IActionResult GetProfile()
        {
            // built-in properties
            var username = "Usser Profile";

            // standard claim types
            var email = "User mail";
            var role = "Role";

            // custom claims
            var userType = "TYpe";

            return Ok(new
            {
                Username = username,
                Email = email,
                Role = role,
                UserType = userType
            });
        }


        [Authorize(AuthenticationSchemes = "AdminScheme")]
        [HttpGet("GetAdminDetails")]
        public IActionResult GetAdminProfile()
        {
            // built-in properties
            var username = "Admin Endpoint";
                //User.Identity?.Name;

            // standard claim types
            var email = "";
            //User.FindFirst(ClaimTypes.Email)?.Value;
            var role = "";
            //User.FindFirst(ClaimTypes.Role)?.Value;

            // custom claims
            var userType = ""; 
                //User.FindFirst("UserType")?.Value;

            return Ok(new
            {
                Username = username,
                Email = email,
                Role = role,
                UserType = userType
            });
        }

        
    }

}



public class LoginModel
{
    public string Username { get; set; }
    public string Password { get; set; }
}
