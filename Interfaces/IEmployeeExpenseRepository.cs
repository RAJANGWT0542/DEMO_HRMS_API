using HRManagement.API.Models.Common;
using HRManagement.API.Models.Request;
using HRManagement.API.Models.Requests;

namespace HRManagement.API.Interfaces
{
    public interface IEmployeeExpenseRepository
    {
        Task<ApiResponse<dynamic>> InsertUpdateEmployeeExpense(
            EmployeeExpenseRequest request);

        Task<ApiResponse<dynamic>> GetEmployeeExpense(
            GetEmployeeExpenseRequest request);

        Task<ApiResponse<dynamic>> GetEmployeeExpenseSummary(
            EmployeeExpenseSummaryRequest request);

        Task<ApiResponse<dynamic>> UpdateEmployeeExpenseStatus(
            UpdateEmployeeExpenseStatusRequest request);
    }
}