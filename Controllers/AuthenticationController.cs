using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Multi_Vendor_E_Commerce.Data.DTOs;
using Multi_Vendor_E_Commerce.Data.Entites;
using Multi_Vendor_E_Commerce.Options;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace Multi_Vendor_E_Commerce.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly JwtOptions _jwtOptions;
        private readonly AppDbContext _context;

        public AuthenticationController(IOptions<JwtOptions> jwtOptions, AppDbContext context)
        {
            _jwtOptions = jwtOptions.Value;
            _context = context;
        }

        [HttpPost]
        [Route("login")]
        public ActionResult<string> Login(LoginDTO request)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == request.Email && x.PasswordHash == request.PasswordHash);
            if (user == null)
            {
                return Unauthorized();
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = _jwtOptions.Issuer,
                Audience = _jwtOptions.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SigningKey)), SecurityAlgorithms.HmacSha256),
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new (ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new(ClaimTypes.Name, user.Name),
                    new(ClaimTypes.Role, user.Role),
                }
                )
            };

            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(securityToken);
            return Ok(accessToken);
        }

        [HttpPost]
        [Route("register")]
        public ActionResult Register(RegisterDTO request)
        {
            if ( _context.Users.Any(u => u.Email == request.Email))
                return Conflict(new { message = "Email is already registered." });

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = request.PasswordHash,
                Phone = request.Phone,
                Role = request.Role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok();
        }

    }
}

