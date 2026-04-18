using ConnectPeople.Dto;

namespace ConnectPeople.IService
{
    public interface IAuthService
    {
        Task<UserRegisterResponseDto> RegisterUserData(UserRegisterDto dto);
    }
}