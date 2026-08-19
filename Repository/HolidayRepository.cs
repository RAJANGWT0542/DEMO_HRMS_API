using System.Data;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Holiday;

namespace HRManagement.API.Repository
{
    public class HolidayRepository : IHolidayRepository
    {
        private readonly DapperContext _context;

        public HolidayRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<dynamic>> GetHolidays(GetHolidayRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@FromDate", request.FromDate);
            parameters.Add("@ToDate", request.ToDate);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetHolidays",
                parameters,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || (int)response.Status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "No holidays found.",
                    Data = null
                };
            }

            var holidays = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = holidays
            };
        }


        public async Task<ApiResponse<dynamic>> GetUpcomingHolidays(
    GetUpcomingHolidayRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);

            // NULL = stored procedure will use current year
            parameters.Add("@Year", request.Year);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetUpcomingHolidays",
                parameters,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || Convert.ToInt32(response.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "No upcoming holidays found.",
                    Data = null
                };
            }

            var holidays = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = Convert.ToString(response.Message),
                Data = holidays
            };
        }



    }
}