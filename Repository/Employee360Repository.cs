using System.Data;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Employee;


namespace HRManagement.API.Repository
{
    public class Employee360Repository : IEmployee360Repository
    {
        private readonly DapperContext _context;

        public Employee360Repository(DapperContext context)
        {
            _context = context;
        }



        public async Task<ApiResponse<dynamic>> GetEmployeeDashboardMonthlyAsync(
            GetEmployeeDashboardMonthlyRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", request.CompanyId);
                parameters.Add("@BranchId", request.BranchId);
                parameters.Add("@EmployeeId", request.EmployeeId);
                parameters.Add("@Month", request.Month);
                parameters.Add("@Year", request.Year);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_GetEmployee360DashboardMonthly",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No dashboard data found.",
                        Data = null
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = Convert.ToInt32(result.Status),
                    Message = Convert.ToString(result.Message),
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null
                };
            }
        }


        public async Task<ApiResponse<dynamic>> GetEmployee360MonthlyAttendanceSummaryAsync(
            GetEmployee360MonthlyAttendanceRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", request.CompanyId);
                parameters.Add("@BranchId", request.BranchId);
                parameters.Add("@EmployeeId", request.EmployeeId);
                parameters.Add("@Month", request.Month);
                parameters.Add("@Year", request.Year);
                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_GetEmployee360MonthlyAttendanceSummary",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Attendance summary not found.",
                        Data = null
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = Convert.ToInt32(result.Status),
                    Message = Convert.ToString(result.Message),
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null
                };
            }
        }


        public async Task<ApiResponse<dynamic>> GetEmployeeLeaveBalanceDashboardAsync(
        GetEmployee360LeaveBalanceDashboardRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", request.CompanyId);
                parameters.Add("@BranchId", request.BranchId);
                parameters.Add("@Year", request.Year);
                parameters.Add("@EmployeeId", request.EmployeeId);
                var result = await connection.QueryAsync<dynamic>(
                    "dbo.SP_GetEmployeeLeaveBalanceDashboard",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                var data = result.ToList();
                if (!data.Any())
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No leave balance data found.",
                        Data = null
                    };
                }
                var firstRow = data.First();
                return new ApiResponse<dynamic>
                {
                    Status = Convert.ToInt32(firstRow.Status),
                    Message = Convert.ToString(firstRow.Message),
                    Data = data
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null
                };
            }
        }









    }
}
