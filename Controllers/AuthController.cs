using Microsoft.AspNetCore.Mvc;
using FreshVeg.API.Data;
using FreshVeg.API.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using FreshVeg.API.Models;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace FreshVeg.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context,IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        [HttpPost("register")]
        public IActionResult Register(RegisterDto model)
        {
            var existingUser = _context.Users.FirstOrDefault(x => x.Email == model.Email);
            
            if (existingUser != null)
            {
                return BadRequest("Email already registered");
            }

            //string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = model.Role
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            if (model.Role == "Vendor")
            {
                var vendor = new Vendor
                {
                    UserId = user.UserId,     
                    VendorName = user.Name,
                    ShopName = "Not Set",
                    IsApproved = true       
                };

                _context.Vendors.Add(vendor);
                _context.SaveChanges();
            }

            return Ok(new { message = "User registered sucessfully" });
        }

        [HttpPost("Login")]
        public IActionResult Login(LoginDto model)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Email == model.Email);

            if (user == null)
                return Unauthorized("Invalid email or password");

            bool isValidPassword = BCrypt.Net.BCrypt.Verify(
               model.Password,
               user.PasswordHash
           );

            if (!isValidPassword)
                return Unauthorized("Invalid email or password");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(
               Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
           );

            var creds = new SigningCredentials(
               key, SecurityAlgorithms.HmacSha256
           );

            var token = new JwtSecurityToken(
               issuer: _configuration["Jwt:Issuer"],
               audience: _configuration["Jwt:Audience"],
               claims: claims,
               expires: DateTime.Now.AddMinutes(
                   Convert.ToDouble(_configuration["Jwt:DurationInMinutes"])
               ),
               signingCredentials: creds
           );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiresIn = _configuration["Jwt:DurationInMinutes"],
                role = user.Role
            });


        }
    }
}
