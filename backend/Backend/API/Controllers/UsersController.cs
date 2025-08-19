using Application.Service;
using Core.Dto.UserDtos;
using Core.Entities;
using Core.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly IUserRepository _userRepository;
        private readonly GenerateToken _generateToken;

        public UsersController(UserService userService, IUserRepository userRepository, GenerateToken generateToken)
        {
            _userService = userService;
            _userRepository = userRepository;
            _generateToken = generateToken;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Core.Dto.UserDtos.RegisterRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingEmail = _userService.GetByEmail(request.Email);
                if (existingEmail != null)
                {
                    return BadRequest(new { Error = "The email is already registed in my client" });
                }

                var user = new User()
                {
                    UserEmail = request.Email,
                    UserName = request.UserName,
                    Password = request.Password,
                    Role = "Normal",
                    CreatedDate = DateTime.Now
                };

                await _userRepository.Add(user);
                await _userRepository.Save();

                var token = _generateToken.GenerateJwtToken(user);
                return Ok(new { Token = token });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
