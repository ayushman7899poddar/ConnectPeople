using ConnectPeople.Dto;
using ConnectPeople.IService;
using Microsoft.AspNetCore.Mvc;

namespace ConnectPeople.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser(UserRegisterDto dto)
        {
            try
            {
                var result = await _authService.RegisterUserData(dto);

                return Ok(new
                {
                   success = true,
                   data = result,
                   message = "User Registered Successfully" 
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                   success = false,
                   message = ex.Message 
                });
            }
        }
    }
}
