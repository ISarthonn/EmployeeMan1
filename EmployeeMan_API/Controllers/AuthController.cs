namespace EmployeeMan_API.Controllers
{
        [ApiController]
        [Route("api/[Controller]")]  
        public class AuthController : ControllerBase
        {
            private readonly AppDbContext _context;
            private readonly IConfiguration _config;
            private readonly PasswordHasher<User> _hasher = new();

            public AuthController(AppDbContext context, IConfiguration config)
            {
                _context = context;
                _config = config;
            }

            //--------REGISTER-----------
            [HttpPost("register")]
            public IActionResult Register([FromBody] RegisterDto dto)
            {
                if (_context.Users.Any(u => u.Email == dto.Email))
                    return BadRequest("Email already exists");

                var user = new User
                {
                    Email = dto.Email,
                    Role = dto.Role ?? "User"
                };

                user.PasswordHash = _hasher.HashPassword(user, dto.Password);

                _context.Users.Add(user);
                _context.SaveChanges();

                return Ok("User registered successfully");
            }

            //----------LOGIN------------
            [HttpPost("login")]
            public IActionResult Login([FromBody] LoginDto dto)
            {
                var user = _context.Users.FirstOrDefault(u => u.Email == dto.Email);
                if (user == null)
                    return Unauthorized("Invalid email or password");

                var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
                if (result == PasswordVerificationResult.Failed)
                    return Unauthorized("Invalid email or password");

            //Create claims 
            var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(20),
                signingCredentials: creds);

                return Ok(new JwtSecurityTokenHandler().WriteToken(token)
                  
                );
            }
        }
        public record RegisterDto(string Email, string Password, string? Role);
        public record LoginDto(string Email, string Password);

}
