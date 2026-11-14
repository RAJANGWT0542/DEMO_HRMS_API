using HRManagement.API.Models;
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
        Task<object> GetAllWorkFromHomeRequests(GetWorkFromHomeRequestsRequest request);
        Task<object> ApproveWorkFromHome(ApproveWorkFromHomeRequest request);
        Task<object> CreateClientSideEmployeeAllowed(CreateClientSideEmployeeAllowedRequest request);
        Task<object> GetClientSideEmployeesAllowed(GetClientSideEmployeesAllowedRequest request);

        Task<ApiResponse<dynamic>> UpdateEmployeeModifyAllowed(UpdateEmployeeModifyAllowedRequest request);
        Task<ApiResponse> GetEmployeeBirthdaysAsync(GetEmployeeBirthdaysRequest request);
        Task<ApiResponse> MarkLeaveApplicationAsReadAsync(int leaveApplicationId);
        Task<ApiResponse> MarkWorkFromHomeAsReadAsync(int workFromHomeId);
        Task<ApiResponse> GetEmployeeSalaryStructure(GetEmployeeSalaryStructureRequest request);
        Task<ApiResponse> GetRecentLeaveApplicationsAsync(GetRecentLeaveApplicationsRequest request);
        Task<ApiResponse<dynamic>> GetEmployeesJoinedLast30Days(GetEmployeesJoinedLast30DaysRequest request);
        Task<IEnumerable<dynamic>> GetSalaryDistributionCTCAsync(int companyId, int branchId);
        Task<dynamic> GetLeaveSummaryAsync(int companyId, int branchId, DateTime fromDate, DateTime toDate);
        Task<IEnumerable<dynamic>> GetTopEarnersWithoutLeaveAsync(int companyId, int branchId, DateTime fromDate, DateTime toDate);
        Task<IEnumerable<dynamic>> GetUnreadEmployeeResignationsAsync(int companyId, int branchId);
        Task<dynamic> MarkEmployeeResignationAsReadAsync(int resignationId);
        Task<IEnumerable<dynamic>> GetEmployeesByDepartmentIdAsync(int departmentId);
        Task<dynamic?> MarkEmployeeAttendance(MarkEmployeeAttendanceRequest request);
        Task<dynamic?> SaveLeaveTypeAsync(SaveLeaveTypeRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeOvertime(GetEmployeeOvertimeRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeOvertimeSettings();
        Task<ApiResponse<dynamic>> SaveEmployeeOvertimeSettings(EmployeeOvertimeSettingsRequest request);
        Task<ApiResponse<dynamic>> UpdateAttendanceOTApproval(UpdateAttendanceOTApprovalRequest request);
        Task<ApiResponse<dynamic>> GetMonthlyOTTrend(int months = 6, int? employeeId = null);
        Task<dynamic> SaveEmployeeAdvanceRequest(EmployeeAdvanceRequestModel model);
        Task<IEnumerable<dynamic>> GetEmployeeAdvanceRequests(
            int? employeeId,
            int? departmentId,
            string? status,
            DateTime? fromDate,
            DateTime? toDate);

        Task<dynamic> UpdateEmployeeAdvanceStatus(EmployeeAdvanceStatusModel model);
        Task<ApiResponse<dynamic>> UpdateEmployeeShift(UpdateEmployeeShiftRequest request);
        Task<ApiResponse<dynamic>> HRApproveRejectLeave(
        HRLeaveApprovalRequest request);
        Task<ApiResponse<dynamic>> UpdateUsersRole(
    UpdateUsersRoleRequest request);

    }
}