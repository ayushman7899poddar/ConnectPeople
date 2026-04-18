using ConnectPeople.Dto;
using ConnectPeople.Entity;
using ConnectPeople.IRepository;
using ConnectPeople.IService;
using Microsoft.AspNetCore.Mvc;

namespace ConnectPeople.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepo;

        public AuthService(IAuthRepository authRepo)
        {
            _authRepo = authRepo;
        }

        public async Task<UserRegisterResponseDto> RegisterUserData(UserRegisterDto dto)
        {
            try
            {
                var registerData = new User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Phone = dto.Phone
                };

                var result = await _authRepo.RegisterUserAsync(registerData);

                var response = MapToUserResponse(result);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private UserRegisterResponseDto MapToUserResponse(User user)
        {
            return new UserRegisterResponseDto
            {
              Id = user.Id,
              Name = user.Name,
              Email = user.Email,
              Phone = user.Phone  
            };
        }
    }
}