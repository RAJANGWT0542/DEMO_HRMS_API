using HRManagement.API.Models.Auth;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Employee;

namespace HRManagement.API.Interfaces
{
    public interface IEmployee360Repository
    {
        Task<ApiResponse<dynamic>> GetEmployeeDashboardMonthlyAsync(GetEmployeeDashboardMonthlyRequest request);
        Task<ApiResponse<dynamic>> GetEmployee360MonthlyAttendanceSummaryAsync(GetEmployee360MonthlyAttendanceRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeLeaveBalanceDashboardAsync(GetEmployee360LeaveBalanceDashboardRequest request);

    }
}