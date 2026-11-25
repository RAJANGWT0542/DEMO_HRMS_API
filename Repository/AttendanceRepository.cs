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

            // Attendance Details
            parameters.Add("@EmployeeId", request.EmployeeId, DbType.Int32);
            parameters.Add("@CheckInTime", request.CheckInTime, DbType.DateTime);
            parameters.Add("@Remarks", request.Remarks, DbType.String);
            parameters.Add("@CreatedBy", request.CreatedBy, DbType.Int32);

            // Location Details
            parameters.Add("@CurrentLatitude", request.CurrentLatitude);
            parameters.Add("@CurrentLongitude", request.CurrentLongitude);

            // Device Details
            parameters.Add("@DeviceName", request.DeviceName, DbType.String);
            parameters.Add("@DeviceIP", request.DeviceIP, DbType.AnsiString);
            parameters.Add("@Address", request.Address, DbType.String);

            // Selfie Image
            parameters.Add(
                "@SelfieImage",
                request.SelfieImage,
                DbType.String,
                size: -1
            );

            // Cloudinary Video Details
            parameters.Add(
                "@VideoUrl",
                request.VideoUrl,
                DbType.String,
                size: -1
            );

            parameters.Add(
                "@PublicId",
                request.PublicId,
                DbType.String,
                size: 500
            );

            parameters.Add(
                "@VideoFormat",
                request.VideoFormat,
                DbType.String,
                size: 50
            );

            parameters.Add(
                "@DurationSeconds",
                request.DurationSeconds,
                DbType.Decimal,
                precision: 18,
                scale: 6
            );

            parameters.Add(
                "@FileSizeBytes",
                request.FileSizeBytes,
                DbType.Int64
            );

            parameters.Add(
                "@VideoWidth",
                request.VideoWidth,
                DbType.Int32
            );

            parameters.Add(
                "@VideoHeight",
                request.VideoHeight,
                DbType.Int32
            );

            parameters.Add(
                "@CloudinaryCreatedAt",
                request.CloudinaryCreatedAt,
                DbType.DateTime2
            );

            using var multi = await connection.QueryMultipleAsync(
                "SP_CheckInAttendanceApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // First result: Status + Message
            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || Convert.ToInt32(response.Status) == 0)
            {
                return new ApiResponse
                {
                    Status = false,
                    Message = response?.Message ?? "Unable to check in.",
                    Data = null
                };
            }

            // Second result: Attendance Details
            var attendance = await multi.ReadFirstOrDefaultAsync<dynamic>();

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
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@EmployeeId", request.EmployeeId, DbType.Int32);
                parameters.Add("@CheckOutTime", request.CheckOutTime, DbType.DateTime);
                parameters.Add("@Remarks", request.Remarks, DbType.String);
                parameters.Add("@ModifiedBy", request.ModifiedBy, DbType.Int32);

                parameters.Add("@CurrentLatitude", request.CurrentLatitude, DbType.Decimal);
                parameters.Add("@CurrentLongitude", request.CurrentLongitude, DbType.Decimal);

                parameters.Add("@DeviceName", request.DeviceName, DbType.String);
                parameters.Add("@DeviceIP", request.DeviceIP, DbType.String);
                parameters.Add("@Address", request.Address, DbType.String);
                parameters.Add("@SelfieImage", request.SelfieImage, DbType.String);

                // Cloudinary Video Details
                parameters.Add("@VideoUrl", request.VideoUrl, DbType.String);
                parameters.Add("@PublicId", request.PublicId, DbType.String);
                parameters.Add("@VideoFormat", request.VideoFormat, DbType.String);
                parameters.Add("@DurationSeconds", request.DurationSeconds, DbType.Decimal);
                parameters.Add("@FileSizeBytes", request.FileSizeBytes, DbType.Int64);
                parameters.Add("@VideoWidth", request.VideoWidth, DbType.Int32);
                parameters.Add("@VideoHeight", request.VideoHeight, DbType.Int32);
                parameters.Add("@CloudinaryCreatedAt", request.CloudinaryCreatedAt, DbType.DateTime2);

                using var multi = await connection.QueryMultipleAsync(
                    "SP_CheckOutAttendanceApp",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                // First result = Status + Message
                var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

                if (response == null || Convert.ToInt32(response.Status) == 0)
                {
                    return new ApiResponse
                    {
                        Status = false,
                        Message = response?.Message ?? "Unable to check out.",
                        Data = null
                    };
                }

                // Second result = Attendance details
                var attendance = await multi.ReadFirstOrDefaultAsync<dynamic>();

                return new ApiResponse
                {
                    Status = true,
                    Message = Convert.ToString(response.Message),
                    Data = attendance
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Status = false,
                    Message = ex.Message,
                    Data = null
                };
            }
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


        public async Task<ApiResponse<dynamic>> GetEmployeeAttendanceVideos(
            GetEmployeeAttendanceVideosRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@EmployeeId", request.EmployeeId, DbType.Int32);
                parameters.Add("@AttendanceId", request.AttendanceId, DbType.Int32);
                parameters.Add("@FromDate", request.FromDate?.Date, DbType.Date);
                parameters.Add("@ToDate", request.ToDate?.Date, DbType.Date);

                var result = await connection.QueryAsync<dynamic>(
                    "SP_GetEmployeeAttendanceVideos",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Attendance videos fetched successfully.",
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

        public async Task<ApiResponse<dynamic>> DeleteAttendanceVideoByPublicIdAsync(string publicIds)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@PublicIds", publicIds, DbType.String, size: -1);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_DeleteAttendanceVideoByPublicId",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response from database.",
                        Data = null
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = Convert.ToInt32(result.Status),
                    Message = Convert.ToString(result.Message) ?? string.Empty,
                    Data = new
                    {
                        DeletedCount = Convert.ToInt32(result.DeletedCount ?? 0)
                    }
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