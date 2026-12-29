using SmartCateenManagement.Model.Auth;
using SmartCateenManagement.Model.Common;

namespace SmartCateenManagement.Domain.Auth;

public interface IAuthService
{
    Task<ApiResponse<AuthResponse>> RegisterExternalAsync(RegisterRequest request);
    Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request);
    Task<ApiResponse<UserProfileDto>> GetProfileAsync(int userId);
    Task<ApiResponse<UserProfileDto>> UpdateProfileAsync(int userId, UpdateProfileRequest request);
}
