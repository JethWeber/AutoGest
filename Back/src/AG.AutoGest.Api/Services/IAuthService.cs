using AG.AutoGest.Api.DTOs.Auth;

namespace AG.AutoGest.Api.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
}
