using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Auth;
using HRManagement.API.Models.Common;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HRManagement.API.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly DapperContext _context;

        public AuthRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<object>> LoginAsync(LoginRequest request)
        {
            using var connection = _context.CreateConnection();
            DynamicParameters parameter = new();
            parameter.Add("@UserName", request.UserName);
            parameter.Add("@Password", request.Password);
            parameter.Add("@IPAddress", request.IPAddress);
            parameter.Add("@DeviceName", request.DeviceName);
            parameter.Add("@DeviceType", request.DeviceType);
            parameter.Add("@BrowserName", request.BrowserName);
            parameter.Add("@OperatingSystem", request.OperatingSystem);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_UserLogin_App",
                parameter,
                commandType: CommandType.StoredProcedure);

            if (result == null)
            {
                return new ApiResponse<object>
                {
                    Status = 0,
                    Message = "Invalid username or password.",
                    Data = null
                };
            }

            return new ApiResponse<object>
            {
                Status = result.Status ?? 0,
                Message = result.Message ?? string.Empty,
                Data = result
            };
        }

        public async Task<ApiResponse<object>> LogoutAsync(int userId)
        {
            using var connection = _context.CreateConnection();

            DynamicParameters parameter = new();

            parameter.Add("@UserId", userId);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_Logout_App",
                parameter,
                commandType: CommandType.StoredProcedure);

            if (result == null)
            {
                return new ApiResponse<object>
                {
                    Status = 0,
                    Message = "Logout failed.",
                    Data = null
                };
            }

            return new ApiResponse<object>
            {
                Status = result.Status ?? 0,
                Message = result.Message ?? string.Empty,
                Data = result
            };
        }



    }
}