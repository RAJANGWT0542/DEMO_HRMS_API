using System.Data;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.AdminHR;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Leave;
using HRManagement.API.Models.OTP;

namespace HRManagement.API.Repository
{
    public class AdminHRRepository : IAdminHRRepository
    {
        private readonly DapperContext _context;
        private readonly IConfiguration _configuration;


        public AdminHRRepository(DapperContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<ApiResponse<dynamic>> GetAdminHRDetails(GetAdminHRDetailsRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@UserId", request.UserId);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetAdminHRDetails",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || (int)response.Status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "No record found.",
                    Data = null
                };
            }

            var adminDetails = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = adminDetails
            };
        }


        public async Task<ApiResponse<dynamic>> GetEmployeeLeaveApplications(
    GetEmployeeLeaveApplicationsRequest request)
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
                commandType: CommandType.StoredProcedure
            );

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || Convert.ToInt32(response.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ??
                              "Unable to fetch leave applications.",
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
        public async Task<ApiResponse<dynamic>> UpdateOTPSettings(
            UpdateOTPSettingsRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@OTPSettingId",
                request.OTPSettingId,
                DbType.Int32
            );

            parameters.Add(
                "@OTPLength",
                request.OTPLength,
                DbType.Int32
            );

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "S_UpdateOTPSettingsApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "OTP setting not found.",
                    Data = null
                };
            }

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = "OTP settings updated successfully.",
                Data = result
            };
        }



        public async Task<ApiResponse<dynamic>> GetEmployeeOTPList()
        {
            using var connection = _context.CreateConnection();

            var records = (
                await connection.QueryAsync<dynamic>("S_GetOTPList", commandType: CommandType.StoredProcedure)
            ).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = "OTP list fetched successfully.",
                Data = records
            };
        }


        public async Task<ApiResponse<dynamic>> GetTodayEmployeesByStatus(GetTodayEmployeesByStatusRequest request)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add(
                "@Status",
                request.Status,
                DbType.String
            );

            var records = (
                await connection.QueryAsync<dynamic>(
                    "S_GetTodayEmployeesByStatus",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )
            ).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = "Employee list fetched successfully.",
                Data = records
            };
        }



    }
}