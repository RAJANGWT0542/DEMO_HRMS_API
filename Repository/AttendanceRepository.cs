using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Common;
using System.Data;

namespace HRManagement.API.Repository
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly DapperContext _context;

        public AttendanceRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse> CheckInAttendance(CheckInAttendanceRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@CheckInTime", request.CheckInTime);
            parameters.Add("@Remarks", request.Remarks);
            parameters.Add("@CreatedBy", request.CreatedBy);

            parameters.Add(
                "@CurrentLatitude",
                request.CurrentLatitude
            );

            parameters.Add(
                "@CurrentLongitude",
                request.CurrentLongitude
            );

            parameters.Add("@DeviceName", request.DeviceName);
            parameters.Add("@DeviceIP", request.DeviceIP);
            parameters.Add("@Address", request.Address);

            parameters.Add(
                "@SelfieImage",
                request.SelfieImage,
                DbType.String,
                size: -1
            );

            using var multi = await connection.QueryMultipleAsync(
                "SP_CheckInAttendanceApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // First result = Status + Message
            var response =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (
                response == null ||
                Convert.ToInt32(response.Status) == 0
            )
            {
                return new ApiResponse
                {
                    Status = false,
                    Message = response?.Message ??
                            "Unable to check in.",
                    Data = null
                };
            }

            // Second result = Attendance details
            var attendance =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse
            {
                Status = true,
                Message = Convert.ToString(response.Message),
                Data = attendance
            };
        }


        public async Task<ApiResponse<dynamic>> GetTodayAttendance(GetTodayAttendanceRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", request.EmployeeId);
            parameter.Add("@CompanyId", request.CompanyId);
            parameter.Add("@BranchId", request.BranchId);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetTodayEmployeeAttendance",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || (int)response.Status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "No attendance found.",
                    Data = null
                };
            }

            var attendance = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = attendance
            };
        }


        public async Task<ApiResponse> CheckOutAttendance(
    CheckOutAttendanceRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@CheckOutTime", request.CheckOutTime);
            parameters.Add("@Remarks", request.Remarks);
            parameters.Add("@ModifiedBy", request.ModifiedBy);

            parameters.Add(
                "@CurrentLatitude",
                request.CurrentLatitude
            );

            parameters.Add(
                "@CurrentLongitude",
                request.CurrentLongitude
            );

            parameters.Add("@DeviceName", request.DeviceName);
            parameters.Add("@DeviceIP", request.DeviceIP);
            parameters.Add("@Address", request.Address);
            parameters.Add("@SelfieImage", request.SelfieImage);

            using var multi = await connection.QueryMultipleAsync(
                "SP_CheckOutAttendanceApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // First result = Status + Message
            var response =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (
                response == null ||
                Convert.ToInt32(response.Status) == 0
            )
            {
                return new ApiResponse
                {
                    Status = false,
                    Message = response?.Message ??
                              "Unable to check out.",
                    Data = null
                };
            }

            // Second result = Attendance details
            var attendance =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse
            {
                Status = true,
                Message = Convert.ToString(response.Message),
                Data = attendance
            };
        }



        public async Task<ApiResponse<dynamic>> GetEmployeeAttendance(
    GetEmployeeAttendanceRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);

            parameters.Add(
                "@FromDate",
                request.FromDate?.Date,
                DbType.Date
            );

            parameters.Add(
                "@ToDate",
                request.ToDate?.Date,
                DbType.Date
            );

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetEmployeeAttendanceById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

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
                              "Unable to fetch employee attendance.",
                    Data = null
                };
            }

            var attendance =
                (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = Convert.ToString(response.Message),
                Data = attendance
            };
        }


        public async Task<ApiResponse<dynamic>> GetEmployeeMonthlyAttendance(
    GetEmployeeMonthlyAttendanceRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@EmployeeId",
                request.EmployeeId,
                DbType.Int32
            );

            parameters.Add(
                "@Month",
                request.Month,
                DbType.Int32
            );

            parameters.Add(
                "@Year",
                request.Year,
                DbType.Int32
            );

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_GetEmployeeMonthlyAttendance",
                parameters,
                commandType: CommandType.StoredProcedure
            );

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
                              "Unable to fetch monthly attendance.",
                    Data = null
                };
            }

            var summary = await multi.ReadFirstOrDefaultAsync<dynamic>();
            var attendance =
                (await multi.ReadAsync<dynamic>()).ToList();
            return new ApiResponse<dynamic>
            {
                Status = 1,

                Message = Convert.ToString(response.Message),

                Data = new
                {
                    Summary = summary,

                    Attendance = attendance
                }
            };
        }

        public async Task<ApiResponse<dynamic>> GetAllEmployeeMonthlyAttendanceAsync(
        int companyId,
        int branchId,
        int? month,
        int? year,
        int? departmentId = null)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add(
                "@CompanyId",
                companyId,
                DbType.Int32
            );

            parameters.Add(
                "@BranchId",
                branchId,
                DbType.Int32
            );
            parameters.Add(
                "@Month",
                month,
                DbType.Int32
            );

            parameters.Add(
                "@Year",
                year,
                DbType.Int32
            );
            parameters.Add(
                "@DepartmentId",
                departmentId,
                DbType.Int32
            );
            using var multi = await connection.QueryMultipleAsync(
                    "SP_GetAllEmployeeMonthlyAttendance",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            var statusResponse =
                await multi.ReadFirstOrDefaultAsync<dynamic>();


            if (statusResponse == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response received from stored procedure.",
                    Data = null
                };
            }

            int status = Convert.ToInt32(
                statusResponse.Status
            );

            string message =
                Convert.ToString(
                    statusResponse.Message
                ) ?? "";


            if (status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = message,
                    Data = null
                };
            }
            var employees =
                (await multi.ReadAsync<dynamic>())
                .ToList();
            var summary =
                await multi.ReadFirstOrDefaultAsync<dynamic>();
            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = message,
                Data = new
                {
                    CompanyId = companyId,
                    BranchId = branchId,
                    Month = month,
                    Year = year,
                    DepartmentId = departmentId,
                    Employees = employees,
                    Summary = summary
                }
            };
        }




    }
}