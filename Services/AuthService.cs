using ConnectPeople.Dto;
using ConnectPeople.Entity;
using ConnectPeople.helpers;
using ConnectPeople.IRepository;
using ConnectPeople.IService;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ConnectPeople.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepo;
        private readonly TokenService _tokenService;

        public AuthService(IAuthRepository authRepo, TokenService tokenService)
        {
            _authRepo = authRepo;
            _tokenService = tokenService;
        }

        public async Task<UserRegisterResponseDto> RegisterUserData(UserRegisterDto dto)
        {
            try
            {
                var EmailExist = await _authRepo.FindUserEmailAsync(dto.Email);

                if(EmailExist)
                {
                    throw new Exception("User email is already exist");
                }

                var numberExist = await _authRepo.FindUserNumber(dto.Phone);

                if(numberExist)
                {
                    throw new Exception("user number is already exist");
                }

                var registerData = new User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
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

        public async Task<AuthResponseDto> LoginUser(LoginDto dto)
        {
            try
            {
                var user = await _authRepo.GetUserByEmailAsync(dto.Email);

                if(user == null)
                {
                    return null;
                }

                // match and verify password
                bool isValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

                if(!isValid)
                {
                    return null;
                }

                // generate access token
                var accessToken = _tokenService.GenerateToken(user);

                // generate refresh token
                var refreshToken = _tokenService.GenerateRefreshToken();

                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

                // update user data with refresh token details
                await _authRepo.UpdateUserAsync(user);

                return new AuthResponseDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                };
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException("error occur while login user",ex);
            }
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        {
            var user = await _authRepo.GetUserByRefreshTokenAsync(refreshToken);

            if(user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
            {
                return null;
            }

            var newAccessToken = _tokenService.GenerateToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            await _authRepo.UpdateUserAsync(user);

            return new AuthResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken  
            };
        }

        public async Task<bool> LogoutUser(string refreshToken)
        {
            try
            {
                var user = await _authRepo.GetUserByRefreshTokenAsync(refreshToken);

                if(user == null)
                {
                    return false;
                }

                user.RefreshToken = null;
                user.RefreshTokenExpiry = null;

                await _authRepo.UpdateUserAsync(user);
                return true;
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException("Error throw while Logout User",ex);
            }
        }
    }
}
