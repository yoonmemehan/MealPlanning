using SmartCateenManagement.Model.Admin;
using SmartCateenManagement.Model.Auth;
using SmartCateenManagement.Model.Common;

namespace SmartCateenManagement.Domain.Admin;

public interface IAccountService
{
    Task<ApiResponse<UserProfileDto>> CreateEmployeeAsync(CreateEmployeeRequest request);
    Task<ApiResponse<UserProfileDto>> CreateKitchenAsync(CreateKitchenRequest request);
    Task<ApiResponse<UserProfileDto>> SetAccountStatusAsync(int userId, bool isActive);
    Task<ApiResponse<List<UserProfileDto>>> GetUsersAsync(string? role = null);
}
