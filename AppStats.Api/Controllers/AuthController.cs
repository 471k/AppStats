using AppStats.Api.DTOs;
using AppStats.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

/*
 * {
      "emri": "Emri1 Mbiemeri1",
      "username": "emer_mbiemer",
      "email": "embiemer@gmail.com",
      "datelindja": "1995-05-05",
      "password": "Password123!",
      "roli": "User"
    }
    {
      "username": "emer_mbiemer",
      "password": "Password123!"
    }        
--------------
      {
      "emri": "Emri2 Mbiemeri2",
      "username": "emer2_mbiemer2",
      "email": "embiemer2@gmail.com",
      "datelindja": "1995-05-05",
      "password": "Password123!",
      "roli": "Admin"
    }
    {
      "username": "emer2_mbiemer2",
      "password": "Password123!"
    }         
--------------
      {
      "emri": "Emri3 Mbiemeri3",
      "username": "emer3_mbiemer3",
      "email": "embiemer3@gmail.com",
      "datelindja": "1993-05-05",
      "password": "Password123!",
      "roli": "Admin"
    }
    {
      "username": "emer3_mbiemer3",
      "password": "Password123!"
    }       
--------------
      {
      "emri": "Regular User",
      "username": "regular_user",
      "email": "regular_user@gmail.com",
      "datelindja": "1993-05-05",
      "password": "Password123!",
      "roli": "User"
    }
    {
      "username": "regular_user",
      "password": "Password123!"
    }
--------------
      {
      "emri": "Regular User2",
      "username": "regular_user2",
      "email": "regular_user2@gmail.com",
      "datelindja": "1993-05-05",
      "password": "Password123!",
      "roli": "User"
    }
    {
      "username": "regular_user2",
      "password": "Password123!"
    }

 */

namespace AppStats.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IConfiguration _config;

        public AuthController(
            UserManager<User> userManager,
            RoleManager<IdentityRole<Guid>> roleManager,
            SignInManager<User> signInManager,
            IConfiguration config)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            // Ensure roles exist
            if (!await _roleManager.RoleExistsAsync("User"))
                await _roleManager.CreateAsync(new IdentityRole<Guid>("User"));

            if (!await _roleManager.RoleExistsAsync("Admin"))
                await _roleManager.CreateAsync(new IdentityRole<Guid>("Admin"));

            // Create new user
            var user = new User
            {
                UserName = dto.Username,
                Email = dto.Email,
                Emri = dto.Emri,
                Datelindja = dto.Datelindja,
                Roli = dto.Roli 
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Assign role based on dto.Roli
            if (dto.Roli != null && dto.Roli.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                await _userManager.AddToRoleAsync(user, "Admin");
            }
            else
            {
                await _userManager.AddToRoleAsync(user, "User");
            }

            return Ok(new { message = "User registered successfully!" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _userManager.FindByNameAsync(dto.Username);
            if (user == null)
                return Unauthorized();

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!result.Succeeded)
                return Unauthorized();

            var roles = await _userManager.GetRolesAsync(user); // get roles from Identity
            var token = GenerateJwtToken(user, roles);

            return Ok(new { token });
        }

        private string GenerateJwtToken(User user, IList<string> roles)
        {
            var jwtSettings = _config.GetSection("Jwt");

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            // Add roles as claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings [ "Key" ]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings [ "Issuer" ],
                audience: jwtSettings [ "Audience" ],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings [ "ExpireMinutes" ])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
