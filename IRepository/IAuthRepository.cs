using ConnectPeople.Dto;
using ConnectPeople.Entity;

namespace ConnectPeople.IRepository
{
    public interface IAuthRepository
    {
        Task<User> RegisterUserAsync(User registerData);
    }
}