using HRManagement.API.Models;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Employee;
using HRManagement.API.Models.Leave;

namespace HRManagement.API.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<ApiResponse> GetEmployees(EmployeeFilterRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeDetails(EmployeeDetailsRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeAttendanceDetails(EmployeeDetailsRequest request);
        Task<ApiResponse<dynamic>> GetAppliedLeaves(GetAppliedLeaveRequest request);
        Task<ApiResponse<dynamic>> ApplyEmployeeLeave(ApplyLeaveRequest request);
        Task<ApiResponse<dynamic>> AllocateEmployeeLeave(AllocateEmployeeLeaveRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeLeaveDashboard(GetEmployeeLeaveDashboardRequest request);
        Task<ApiResponse<dynamic>> ApproveRejectLeave(ApproveRejectLeaveRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeLeaveStatus(GetEmployeeLeaveStatusRequest request);
    }
}
