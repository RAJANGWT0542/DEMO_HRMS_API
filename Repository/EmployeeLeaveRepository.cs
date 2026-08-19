using System.Data;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.EmployeeLeave;
using HRManagement.API.Models.Leave;

namespace HRManagement.API.Repository
{
    public class EmployeeLeaveRepository : IEmployeeLeaveRepository
    {
        private readonly DapperContext _context;

        public EmployeeLeaveRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<dynamic>> GetEmployeeRecentLeaveRequests(GetEmployeeRecentLeaveRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetEmployeeRecentLeaveRequests",
                parameters,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || (int)response.Status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "No leave requests found.",
                    Data = null
                };
            }

            var leaveRequests = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = leaveRequests
            };
        }

        public async Task<ApiResponse<dynamic>> GetEmployeeLeaveApplications(GetEmployeeLeaveApplicationsRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@FromDate", request.FromDate?.Date, DbType.Date);
            parameters.Add("@ToDate", request.ToDate?.Date, DbType.Date);
            parameters.Add("@PageNumber", request.PageNumber <= 0 ? 1 : request.PageNumber);
            parameters.Add("@PageSize", request.PageSize <= 0 ? 50 : request.PageSize);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetEmployeeLeaveApplications",
                parameters,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || Convert.ToInt32(response.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "Unable to fetch leave applications.",
                    Data = null
                };
            }

            var records = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = Convert.ToString(response.Message),
                Data = new
                {
                    TotalRecords = Convert.ToInt32(response.TotalRecords),
                    TotalPages = Convert.ToInt32(response.TotalPages),
                    CurrentPage = Convert.ToInt32(response.CurrentPage),
                    PageSize = Convert.ToInt32(response.PageSize),
                    Records = records
                }
            };
        }
    }
}