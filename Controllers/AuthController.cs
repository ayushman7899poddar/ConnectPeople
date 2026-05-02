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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserProfile(int id)
        {
            try
            {
                var result = await _authService.GetUserProfile(id);

                if(result == null)
                {
                    return NotFound("User is not found with this id");
                }

                return Ok(new
                {
                   success = true,
                   data = result,
                   message = "User Profile is Successfully Fetch" 
                });
            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                   success = false,
                   message = ex.Message 
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserProfileById(int id, UpdateUserProfileDto dto)
        {
            try
            {
                var result = await _authService.UpdateUserProfileDataById(id, dto);

                return Ok(new
                {
                   success = true,
                   data = result,
                   message = "User Profile is Successfully Updated By Id" 
                });
            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                   success = false,
                   message = ex.Message 
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserById(int id)
        {
            try
            {
                var result = await _authService.DeleteUserById(id);

                return Ok(new
                {
                   success = true,
                   data =result,
                   message = "User is Successfully Deleted" 
                });
            }
            catch(Exception ex)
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