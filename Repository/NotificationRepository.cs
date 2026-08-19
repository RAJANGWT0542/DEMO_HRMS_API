using System.Data;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Notification;

namespace HRManagement.API.Repository
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly DapperContext _context;

        public NotificationRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<dynamic>> SaveFCMToken(
            SaveFCMTokenRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@FCMToken", request.FCMToken);
            parameters.Add("@DeviceName", request.DeviceName);
            parameters.Add("@DeviceType", request.DeviceType);

            using var multi = await connection.QueryMultipleAsync(
                "SP_SaveEmployeeFCMTokenApp",
                parameters,
                commandType: CommandType.StoredProcedure);

            var response =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null ||
                Convert.ToInt32(response.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ??
                              "Unable to save FCM token.",
                    Data = null
                };
            }

            var tokenData =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = Convert.ToString(response.Message),
                Data = tokenData
            };
        }


        public async Task<string?> GetEmployeeFCMToken(int employeeId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", employeeId);

            return await connection.QueryFirstOrDefaultAsync<string>(
                @"SELECT TOP 1 FCMToken
          FROM EmployeeFCMTokensApp
          WHERE EmployeeId = @EmployeeId
            AND IsActive = 1
          ORDER BY FCMTokenId DESC",
                parameters);
        }



        public async Task<int> GetEmployeeIdByLeaveApplication(
    int leaveApplicationId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@LeaveApplicationId",
                leaveApplicationId);

            var employeeId = await connection.QueryFirstOrDefaultAsync<int?>(
                @" SELECT EmployeeId
            FROM dbo.LeaveApplicationsApp
            WHERE LeaveApplicationId = @LeaveApplicationId ",
                parameters);

            return employeeId ?? 0;
        }
    }
}