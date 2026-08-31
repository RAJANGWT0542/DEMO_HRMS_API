using HRManagement.API.Models.AdminHR;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Common;


namespace HRManagement.API.Interfaces
{
    public interface IChangePasswordRepository
    {
        Task<ApiResponse<dynamic>> SendChangePasswordOtpAsync(
            SendChangePasswordOtpRequest request);

        Task<ApiResponse<dynamic>> VerifyChangePasswordOtpAsync(
            VerifyChangePasswordOtpRequest request);

        Task<ApiResponse<dynamic>> ChangePasswordAfterOtpAsync(
            ChangePasswordAfterOtpRequest request);
    }
}