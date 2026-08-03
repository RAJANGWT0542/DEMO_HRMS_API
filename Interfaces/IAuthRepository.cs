using HRManagement.API.Models.Auth;
using HRManagement.API.Models.Common;

namespace HRManagement.API.Interfaces
{
    public interface IAuthRepository
    {
        Task<ApiResponse<object>> LoginAsync(LoginRequest request);

        Task<ApiResponse<object>> LogoutAsync(int userId);
    }
}