using ConnectPeople.Dto;
using ConnectPeople.Entity;

namespace ConnectPeople.IService
{
    public interface IAuthService
    {
        Task<UserRegisterResponseDto> RegisterUserData(UserRegisterDto dto);
        Task<User?> GetUserProfile(int id);
        Task<User?> UpdateUserProfileDataById(int id, UpdateUserProfileDto dto);
        Task<User> DeleteUserById (int id);
        Task<AuthResponseDto> LoginUser(LoginDto dto);
        Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
        Task<bool> LogoutUser(string refreshToken);
    }
}
