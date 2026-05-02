using ConnectPeople.Dto;
using ConnectPeople.Entity;
using ConnectPeople.IRepository;
using ConnectPeople.IService;
using Microsoft.AspNetCore.Http.HttpResults;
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

        public async Task<User?> GetUserProfile(int id)
        {
            try
            {
                var existedUser = await _authRepo.GetUserByIdAsync(id);

                return existedUser;
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException("Error throw While Fetch User Profile",ex);
            }
        }

        public async Task<User> UpdateUserProfileDataById(int id, UpdateUserProfileDto dto)
        {
            try
            {
                var response = await _authRepo.UpdateUserProfileDataByIdAsync(id, dto);

                return response;
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException("Error occur while Update User Profile By Id",ex);
            }
        }

        public async Task<User> DeleteUserById(int id)
        {
            try
            {
                var userData = await _authRepo.GetUserByIdAsync(id);

                if(userData == null)
                {
                    return null;
                }

                var response = await _authRepo.DeleteUserByIdAsync(userData);
                return  response;
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException("Error throw while Delete User By Id",ex);
            }
        }
    }
}