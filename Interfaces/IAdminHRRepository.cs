using HRManagement.API.Models.AdminHR;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Leave;
using HRManagement.API.Models.OTP;

namespace HRManagement.API.Interfaces
{
    public interface IAdminHRRepository
    {
        Task<ApiResponse<dynamic>> GetAdminHRDetails(GetAdminHRDetailsRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeLeaveApplications(GetEmployeeLeaveApplicationsRequest request);
        Task<ApiResponse<dynamic>> UpdateOTPSettings(UpdateOTPSettingsRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeOTPList();
        Task<ApiResponse<dynamic>> GetTodayEmployeesByStatus(GetTodayEmployeesByStatusRequest request);

    }
}