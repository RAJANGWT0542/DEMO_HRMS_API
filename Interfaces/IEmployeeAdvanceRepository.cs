using HRManagement.API.Models;

namespace HRManagement.API.Interfaces
{
    public interface IEmployeeAdvanceRepository
    {
        Task<dynamic?> GetEmployeeAdvanceDashboardAsync(
            EmployeeAdvanceDashboardRequest request);

        Task<IEnumerable<dynamic>> GetPendingAdvanceRequestsAsync(
        int financialYearStart,
        int? employeeId = null,
        int? departmentId = null);


        Task<IEnumerable<dynamic>> GetApprovedAdvanceRequestsAsync(
        int financialYearStart,
        int? employeeId = null,
        int? departmentId = null);

        Task<dynamic?> RecordAdvanceRepaymentAsync(
        RecordAdvanceRepaymentRequest request);
        Task<dynamic> GetEmployeeAdvanceSalarySummaryAsync(int employeeId);
        Task<dynamic?> GetEmployeeCurrentMonthAdvanceAsync(
           EmployeeCurrentMonthAdvanceRequest request
       );


    }
}