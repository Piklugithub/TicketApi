using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TicketApi.Entities;
using TicketApi.Models;
using TicketApi.Repositories;

namespace TicketApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;

        public UsersController(IUserRepository userRepo, IConfiguration config, IMapper mapper)
        {
            _userRepo = userRepo;
            _config = config;
            _mapper = mapper;
        }

        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userRepo.GetAllAsync();
            var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
            return Ok(userDtos);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);
            if (user == null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Ok(new { success = false, message = "Invalid credentials" });

            var userDto = _mapper.Map<UserDto>(user);
            return Ok(new { success = true, user = userDto });
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] RegisterDto dto)
        {
            if (await _userRepo.EmailExistsAsync(dto.Email))
                return BadRequest("Email already registered");

            var user = _mapper.Map<User>(dto);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            if (dto.ProfilePictureFile != null)
            {
                using var ms = new MemoryStream();
                await dto.ProfilePictureFile.CopyToAsync(ms);
                user.ProfilePicture = ms.ToArray();
            }

            await _userRepo.AddAsync(user);
            return Ok(new { message = "Registration successful" });
        }       
    }
}
