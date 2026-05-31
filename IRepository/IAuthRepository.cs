using ConnectPeople.Dto;
using ConnectPeople.Entity;

namespace ConnectPeople.IRepository
{
    public interface IAuthRepository
    {
        Task<User> RegisterUserAsync(User registerData);
        Task<User> GetUserByIdAsync(int id);
        Task<User> UpdateUserProfileDataByIdAsync(int id, UpdateUserProfileDto dto);
        Task<User> DeleteUserByIdAsync(User userData);
        Task<User?> GetUserByEmailAsync(string email);
        Task UpdateUserAsync(User user);
        Task<User?> GetUserByRefreshTokenAsync(string refreshToken);
        Task<bool> FindUserEmailAsync(string email);
        Task<bool> FindUserNumber(string number);
    }
}
