using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Employee;
using System.Data;
using HRManagement.API.Models.Request;

namespace HRManagement.API.Repository
{
    public class CommonRepository : ICommonRepository
    {
        private readonly DapperContext _context;

        public CommonRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<dynamic>> GetAddressByPincode(GetAddressByPincodeRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();
            parameter.Add("@Pincode", request.Pincode);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetAddressByPincode",
                parameter,
                commandType: CommandType.StoredProcedure);

            // Read first result set (Status + Message)
            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || Convert.ToInt32(response.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "No records found.",
                    Data = null
                };
            }

            // Read second result set (Address List)
            var data = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = Convert.ToString(response.Message),
                Data = data
            };
        }


        public async Task<ApiResponse<dynamic>> GetLeaveTypes()
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetLeaveTypes",
                commandType: CommandType.StoredProcedure
            );

            // First result: Status + Message
            var response =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (
                response == null ||
                Convert.ToInt32(response.Status) == 0
            )
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ??
                              "Unable to fetch leave types.",
                    Data = null
                };
            }

            // Second result: Leave types
            var leaveTypes =
                (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = Convert.ToString(response.Message),
                Data = leaveTypes
            };
        }


        public async Task<ApiResponse<dynamic>> GetAllRoles()
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetAllRolesApp",
                commandType: CommandType.StoredProcedure
            );

            var roles = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = roles.Count > 0
                    ? "Roles fetched successfully."
                    : "No roles found.",
                Data = roles
            };
        }

        public async Task<object> SaveEmployeeProfileImage(
        SaveEmployeeProfileImageRequest request)
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_SaveEmployeeProfileImageApp",
                new
                {
                    EmployeeId = request.EmployeeId,
                    ProfileImageBase64 = request.ProfileImageBase64,
                    ContentType = request.ContentType,
                    FileName = request.FileName,
                    CreatedBy = request.CreatedBy
                },
                commandType: CommandType.StoredProcedure
            );

            // Result 1: Status + Message
            var response = await multi.ReadFirstOrDefaultAsync();

            if (response == null)
            {
                return new
                {
                    Status = 0,
                    Message = "Unable to save profile image.",
                    Data = (object?)null
                };
            }

            // Error response
            if (response.Status == 0)
            {
                return new
                {
                    Status = 0,
                    Message = response.Message,
                    Data = (object?)null
                };
            }

            // Result 2: Profile image data
            var data = await multi.ReadFirstOrDefaultAsync();

            return new
            {
                Status = response.Status,
                Message = response.Message,
                Data = data
            };
        }


        public async Task<ApiResponse<dynamic>> UpdateRole(
            UpdateRoleRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@RoleId",
                request.RoleId,
                DbType.Int32
            );

            parameters.Add(
                "@RoleName",
                request.RoleName,
                DbType.String
            );

            parameters.Add(
                "@Description",
                request.Description,
                DbType.String
            );

            parameters.Add(
                "@IsActive",
                request.IsActive,
                DbType.Boolean
            );

            parameters.Add(
                "@ModifiedBy",
                request.ModifiedBy,
                DbType.Int32
            );

            using var multi = await connection.QueryMultipleAsync(
                "SP_UpdateRole",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // First result set
            // Status + Message
            var response =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message =
                        "Stored procedure did not return any response.",
                    Data = null
                };
            }

            int status =
                Convert.ToInt32(response.Status ?? 0);

            string message =
                Convert.ToString(response.Message) ?? "";

            // Failed / unauthorized
            if (status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = message,
                    Data = null
                };
            }

            // Second result set
            // Updated Role
            var role =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = status,
                Message = message,
                Data = role
            };
        }







    }
}
