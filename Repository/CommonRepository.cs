using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Common;
using System.Data;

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




    }
}
