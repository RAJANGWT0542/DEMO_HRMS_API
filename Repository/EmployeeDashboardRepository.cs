using System.Data;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Dashboard;

namespace HRManagement.API.Repository
{
    public class EmployeeDashboardRepository : IEmployeeDashboardRepository
    {
        private readonly DapperContext _context;

        public EmployeeDashboardRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<dynamic>> GetEmployeeDashboard(GetEmployeeDashboardRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@FromDate", request.FromDate);
            parameters.Add("@ToDate", request.ToDate);

            var data = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_GetEmployeeDashboard",
                parameters,
                commandType: CommandType.StoredProcedure);

            if (data == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Dashboard not found.",
                    Data = null
                };
            }

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = "Dashboard fetched successfully.",
                Data = data
            };
        }
    }
}