using LoginAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LoginAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }


    [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
                return Unauthorized("Incorrect Email or Passeword ");

          
            if (user.PasswordHash != request.Password)
                return Unauthorized("Incorrect Email or Passeword ");

            return Ok(new UserDto
            {
                Id = user.Id,
                Email = user.Email
            });
        }
    }
}
