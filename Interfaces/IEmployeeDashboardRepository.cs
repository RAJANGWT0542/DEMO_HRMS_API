using HRManagement.API.Models.Common;
using HRManagement.API.Models.Dashboard;

namespace HRManagement.API.Interfaces
{
    public interface IEmployeeDashboardRepository
    {
        Task<ApiResponse<dynamic>> GetEmployeeDashboard(GetEmployeeDashboardRequest request);
    }
}