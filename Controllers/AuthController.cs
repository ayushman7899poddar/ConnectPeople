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

        [HttpPost("login")]
        public async  Task<IActionResult> LoginUser(LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginUser(dto);

                if(result == null)
                {
                    return Unauthorized("Invalid Credentials");
                }

                return Ok(new
                {
                   success = true,
                   data = result,
                   message = "User is Successfully Login" 
                });
            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.ToString()
                });
            }
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshTokenAsync(RefreshTokenRequestDto dto)
        {
            try
            {
                var result = await _authService.RefreshTokenAsync(dto.RefreshToken);

                if(result == null)
                {
                    return Unauthorized("Invalid Refresh Token");
                }

                return Ok(new
                {
                    success = true,
                    data = result 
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

        [HttpPost("logout")]
        public async Task<IActionResult> LogoutUsers(RefreshTokenRequestDto dto)
        {
            try
            {
                var result = await _authService.LogoutUser(dto.RefreshToken);
    
                if(result == null)
                {
                    return BadRequest("Invalid Token");
                }
    
                return Ok(new
                {
                   success = true,
                   data = result,
                   message = "User is Successfully Logout" 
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
