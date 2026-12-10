using MovieStoreApi.DTOs;

namespace MovieStoreApi.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    }
}
