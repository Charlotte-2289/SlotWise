using SlotWiseAPI.Dtos;

namespace SlotWiseAPI.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto> RegisterAsync(RegisterUserRequest dto);
        Task<LoginResponseDto> LoginAsync(LoginUserRequest dto);
        Task<UserResponse>? GetUserProfileAsync(Guid userID);
    }
}
