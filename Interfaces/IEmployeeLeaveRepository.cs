using HRManagement.API.Models.Common;
using HRManagement.API.Models.EmployeeLeave;
using HRManagement.API.Models.Leave;

namespace HRManagement.API.Interfaces
{
    public interface IEmployeeLeaveRepository
    {
        Task<ApiResponse<dynamic>> GetEmployeeRecentLeaveRequests(GetEmployeeRecentLeaveRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeLeaveApplications(GetEmployeeLeaveApplicationsRequest request);
    }
}