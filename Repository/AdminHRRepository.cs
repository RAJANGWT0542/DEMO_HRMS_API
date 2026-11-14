using System.Data;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models;
using HRManagement.API.Models.AdminHR;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Employee;
using HRManagement.API.Models.Leave;
using HRManagement.API.Models.OTP;
using Microsoft.Data.SqlClient;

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


        public async Task<object> GetAllWorkFromHomeRequests(
        GetWorkFromHomeRequestsRequest request)
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_GetAllWorkFromHomeRequestsApp",
                new
                {
                    AppliedFromDate = request.AppliedFromDate?.Date,
                    AppliedToDate = request.AppliedToDate?.Date,
                    IsApproved = request.IsApproved,
                    EmployeeId = request.EmployeeId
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
                    Message = "Unable to fetch work from home requests.",
                    Data = (object?)null
                };
            }

            // Result 2: WFH requests
            var data = (await multi.ReadAsync()).ToList();

            return new
            {
                Status = response.Status,
                Message = response.Message,
                Data = data
            };
        }



        public async Task<object> ApproveWorkFromHome(
        ApproveWorkFromHomeRequest request)
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_ApproveWorkFromHomeApp",
                new
                {
                    WorkFromHomeId = request.WorkFromHomeId,
                    ApprovedBy = request.ApprovedBy,
                    ActionType = request.ActionType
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
                    Message = "Unable to process work from home request.",
                    Data = (object?)null
                };
            }

            // Validation error / already approved / already rejected
            if (response.Status == 0)
            {
                return new
                {
                    Status = 0,
                    Message = response.Message,
                    Data = (object?)null
                };
            }

            // Result 2: Updated WFH request
            var data = await multi.ReadFirstOrDefaultAsync();

            return new
            {
                Status = response.Status,
                Message = response.Message,
                Data = data
            };
        }


        public async Task<object> CreateClientSideEmployeeAllowed(
        CreateClientSideEmployeeAllowedRequest request)
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_CreateClientSideEmployeeAllowedApp",
                new
                {
                    EmployeeId = request.EmployeeId,
                    HospitalId = request.HospitalId,
                    HospitalName = request.HospitalName,
                    FromDate = request.FromDate.Date,
                    ToDate = request.ToDate.Date,
                    IsAllowed = request.IsAllowed,
                    IsActive = request.IsActive,
                    Reason = request.Reason,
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
                    Message = "Unable to create employee hospital service permission.",
                    Data = (object?)null
                };
            }

            // Validation / duplicate error
            if (response.Status == 0)
            {
                return new
                {
                    Status = 0,
                    Message = response.Message,
                    Data = (object?)null
                };
            }

            // Result 2: Created permission
            var data = await multi.ReadFirstOrDefaultAsync();

            return new
            {
                Status = response.Status,
                Message = response.Message,
                Data = data
            };
        }


        public async Task<object> GetClientSideEmployeesAllowed(
        GetClientSideEmployeesAllowedRequest request)
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_GetClientSideEmployeesAllowedApp",
                new
                {
                    EmployeeId = request.EmployeeId,
                    HospitalId = request.HospitalId,
                    IsAllowed = request.IsAllowed,
                    FromDate = request.FromDate?.Date,
                    ToDate = request.ToDate?.Date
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
                    Message = "Unable to fetch employee hospital permissions.",
                    Data = new List<object>()
                };
            }

            // Validation / error
            if (response.Status == 0)
            {
                return new
                {
                    Status = 0,
                    Message = response.Message,
                    Data = new List<object>()
                };
            }

            // Result 2: Permission List
            var data = (await multi.ReadAsync()).ToList();

            return new
            {
                Status = response.Status,
                Message = response.Message,
                Data = data
            };
        }



        public async Task<ApiResponse<dynamic>> UpdateEmployeeModifyAllowed(
        UpdateEmployeeModifyAllowedRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@EmployeeId",
                request.EmployeeId,
                DbType.Int32
            );

            parameters.Add(
                "@ModifyAllowed",
                request.ModifyAllowed,
                DbType.Boolean
            );

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_UpdateEmployeeModifyAllowed",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // Result 1: Status + Message
            var response =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response returned from stored procedure.",
                    Data = null
                };
            }

            if (Convert.ToInt32(response.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = Convert.ToString(response.Message),
                    Data = null
                };
            }

            // Result 2: Updated employee
            var employee =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = Convert.ToString(response.Message),
                Data = employee
            };
        }


        public async Task<ApiResponse> GetEmployeeBirthdaysAsync(
    GetEmployeeBirthdaysRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@CompanyId",
                request.CompanyId,
                DbType.Int32
            );

            parameters.Add(
                "@BranchId",
                request.BranchId,
                DbType.Int32
            );

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_GetEmployeeBirthdays",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // First result set - Status / Message
            var status =
                await multi.ReadFirstOrDefaultAsync<ApiResponse>();

            // Second result set - Birthday employees
            var employees =
                (await multi.ReadAsync()).ToList();

            return new ApiResponse
            {
                Status = status?.Status ?? false,
                Message = status?.Message ??
                          "No response from procedure.",
                Data = employees
            };
        }


        public async Task<ApiResponse> MarkLeaveApplicationAsReadAsync(
    int leaveApplicationId
)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@LeaveApplicationId",
                leaveApplicationId,
                DbType.Int32
            );

            var result =
                await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_MarkLeaveApplicationAsRead",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

            if (result == null)
            {
                return new ApiResponse
                {
                    Status = false,
                    Message = "No response returned from stored procedure.",
                    Data = null
                };
            }

            return new ApiResponse
            {
                Status = Convert.ToInt32(result.Status) == 1,

                Message = Convert.ToString(result.Message)
                          ?? "Operation completed.",

                Data = result
            };
        }


        public async Task<ApiResponse> MarkWorkFromHomeAsReadAsync(
            int workFromHomeId
        )
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@WorkFromHomeId",
                workFromHomeId,
                DbType.Int32
            );

            var result =
                await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_MarkWorkFromHomeAsRead",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

            if (result == null)
            {
                return new ApiResponse
                {
                    Status = false,
                    Message = "No response returned from stored procedure.",
                    Data = null
                };
            }

            return new ApiResponse
            {
                Status = Convert.ToInt32(result.Status) == 1,

                Message = Convert.ToString(result.Message)
                          ?? "Operation completed.",

                Data = result
            };
        }


        public async Task<ApiResponse> GetEmployeeSalaryStructure(
        GetEmployeeSalaryStructureRequest request)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", request.CompanyId, DbType.Int32);
            parameters.Add("@BranchIds", request.BranchIds, DbType.String);
            parameters.Add("@EmployeeId", request.EmployeeId, DbType.Int32);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetEmployeeSalaryStructureByBranch",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // Result 1: Status + Message
            var status = await multi.ReadFirstOrDefaultAsync<ApiResponse>();

            // Result 2: Employee Salary Structure
            var data = (await multi.ReadAsync()).ToList();

            return new ApiResponse
            {
                Status = Convert.ToInt32(status.Status) == 1,
                Message = Convert.ToString(status.Message)
                          ?? "Operation completed.",
                Data = data
            };
        }


        public async Task<ApiResponse> GetRecentLeaveApplicationsAsync(
        GetRecentLeaveApplicationsRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add(
                    "@CompanyId",
                    request.CompanyId,
                    DbType.Int32
                );

                parameters.Add(
                    "@BranchId",
                    request.BranchId,
                    DbType.Int32
                );

                var data = await connection.QueryAsync(
                    "SP_GetRecentLeaveApplicationsApp",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return new ApiResponse
                {
                    Status = true,
                    Message = "Recent leave applications fetched successfully.",
                    Data = data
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

        public async Task<ApiResponse<dynamic>> GetEmployeesJoinedLast30Days(
            GetEmployeesJoinedLast30DaysRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@CompanyId", request.CompanyId);
                parameters.Add("@BranchId", request.BranchId);
                parameters.Add("@DepartmentId", request.DepartmentId);
                var employees = await connection.QueryAsync(
                    "SP_GetEmployeesJoinedLast30Days",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Employees joined in the last 30 days fetched successfully.",
                    Data = employees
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



        public async Task<IEnumerable<dynamic>> GetSalaryDistributionCTCAsync(
        int companyId,
        int branchId)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@BranchId", branchId);

            var result = await connection.QueryAsync(
                "SP_GetSalaryDistributionCTC",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        public async Task<dynamic> GetLeaveSummaryAsync(
        int companyId,
        int branchId,
        DateTime fromDate,
        DateTime toDate)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@BranchId", branchId);
            parameters.Add("@FromDate", fromDate.Date);
            parameters.Add("@ToDate", toDate.Date);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetLeaveSummary",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var summary = await multi.ReadFirstOrDefaultAsync();

            var leaves = (await multi.ReadAsync()).ToList();

            return new
            {
                Summary = summary,
                Leaves = leaves
            };
        }


        public async Task<IEnumerable<dynamic>> GetTopEarnersWithoutLeaveAsync(
        int companyId,
        int branchId,
        DateTime fromDate,
        DateTime toDate)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@BranchId", branchId);
            parameters.Add("@FromDate", fromDate.Date);
            parameters.Add("@ToDate", toDate.Date);

            var result = await connection.QueryAsync(
                "SP_GetTopEarnersWithoutLeave",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<IEnumerable<dynamic>> GetUnreadEmployeeResignationsAsync(
        int companyId,
        int branchId)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId);
            parameters.Add("@BranchId", branchId);
            var result = await connection.QueryAsync<dynamic>(
                "SP_GetUnreadEmployeeResignations",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        public async Task<dynamic> MarkEmployeeResignationAsReadAsync(int resignationId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@ResignationId", resignationId);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_MarkEmployeeResignationAsRead",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        public async Task<IEnumerable<dynamic>> GetEmployeesByDepartmentIdAsync(
        int departmentId)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add(
                "@DepartmentId",
                departmentId,
                DbType.Int32
            );
            var result = await connection.QueryAsync(
                "SP_GetEmployeesByDepartmentIdApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }




        public async Task<dynamic?> MarkEmployeeAttendance(
            MarkEmployeeAttendanceRequest request)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@CreatedBy", request.CreatedBy);
            parameters.Add("@AttendanceDate", request.AttendanceDate, DbType.Date);
            parameters.Add("@CheckInTime", request.CheckInTime, DbType.DateTime);
            parameters.Add("@AttendanceStatus", request.AttendanceStatus);
            parameters.Add("@Remarks", request.Remarks);
            parameters.Add("@Latitude", request.Latitude, DbType.Decimal);
            parameters.Add("@Longitude", request.Longitude, DbType.Decimal);
            parameters.Add("@DeviceName", request.DeviceName);
            parameters.Add("@DeviceIP", request.DeviceIP);
            parameters.Add("@Address", request.Address);
            parameters.Add("@WorkMode", request.WorkMode);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.SP_MarkEmployeeAttendance",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        public async Task<dynamic?> SaveLeaveTypeAsync(SaveLeaveTypeRequest request)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add("@LeaveTypeId", request.LeaveTypeId);
            parameters.Add("@LeaveCode", request.LeaveCode);
            parameters.Add("@LeaveName", request.LeaveName);
            parameters.Add("@Description", request.Description);
            parameters.Add("@IsPaid", request.IsPaid);
            parameters.Add("@MaxDaysPerYear", request.MaxDaysPerYear);
            parameters.Add("@CanCarryForward", request.CanCarryForward);
            parameters.Add("@MaxCarryForwardDays", request.MaxCarryForwardDays);
            parameters.Add("@GenderApplicable", request.GenderApplicable);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@CreatedBy", request.CreatedBy);
            parameters.Add("@ModifiedBy", request.ModifiedBy);

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_SaveLeaveTypeApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }


        public async Task<ApiResponse<dynamic>> GetEmployeeOvertime(
        GetEmployeeOvertimeRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add(
                    "@FromDate",
                    request.FromDate,
                    DbType.Date
                );

                parameters.Add(
                    "@ToDate",
                    request.ToDate,
                    DbType.Date
                );

                parameters.Add(
                    "@EmployeeId",
                    request.EmployeeId,
                    DbType.Int32
                );

                parameters.Add(
                    "@PageNumber",
                    request.PageNumber,
                    DbType.Int32
                );

                parameters.Add(
                    "@PageSize",
                    request.PageSize,
                    DbType.Int32
                );

                var result = (await connection.QueryAsync<dynamic>(
                    "dbo.SP_GetEmployeeOvertime",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).ToList();

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = result.Count > 0
                        ? "Overtime data retrieved successfully."
                        : "No overtime data found.",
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


        public async Task<ApiResponse<dynamic>> GetEmployeeOvertimeSettings()
        {
            try
            {
                using var connection = _context.CreateConnection();
                var result = await connection.QueryAsync<dynamic>(
                    "SP_GetEmployeeOvertimeSettings",
                    commandType: CommandType.StoredProcedure
                );

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Employee overtime settings fetched successfully.",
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


        public async Task<ApiResponse<dynamic>> SaveEmployeeOvertimeSettings(
            EmployeeOvertimeSettingsRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@OvertimeSettingId", request.OvertimeSettingId);
                parameters.Add("@DayType", request.DayType);
                parameters.Add("@DayName", request.DayName);
                parameters.Add("@NormalWorkingHours", request.NormalWorkingHours);
                parameters.Add("@OvertimeEligibleAfterHours", request.OvertimeEligibleAfterHours);
                parameters.Add("@OvertimeMultiplier", request.OvertimeMultiplier);
                parameters.Add("@MinimumOTMinutes", request.MinimumOTMinutes);
                parameters.Add("@IsOTAllowed", request.IsOTAllowed);
                parameters.Add("@IsActive", request.IsActive);
                parameters.Add("@CreatedBy", request.CreatedBy);
                parameters.Add("@ModifiedBy", request.ModifiedBy);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_SaveEmployeeOvertimeSettings",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = request.OvertimeSettingId == 0
                        ? "Overtime settings added successfully."
                        : "Overtime settings updated successfully.",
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


        public async Task<ApiResponse<dynamic>> UpdateAttendanceOTApproval(
            UpdateAttendanceOTApprovalRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@AttendanceId", request.AttendanceId);
                parameters.Add("@OTApproved", request.OTApproved);
                parameters.Add("@ModifiedBy", request.ModifiedBy);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SP_UpdateAttendanceOTApproval",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (result == null || (int)result.Status == 0)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = result?.Message ?? "Unable to update overtime approval.",
                        Data = null
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = result.Message,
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


        public async Task<ApiResponse<dynamic>> GetMonthlyOTTrend(
            int months = 6,
            int? employeeId = null)
        {
            try
            {
                if (months < 1 || months > 6)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Months must be between 1 and 6.",
                        Data = null
                    };
                }

                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@Months", months);
                parameters.Add("@EmployeeId", employeeId);

                var result = await connection.QueryAsync<dynamic>(
                    "SP_GetMonthlyOTTrend",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Monthly OT trend fetched successfully.",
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



        public async Task<dynamic> SaveEmployeeAdvanceRequest(EmployeeAdvanceRequestModel model)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@AdvanceRequestId", model.AdvanceRequestId);
                parameters.Add("@EmployeeId", model.EmployeeId);
                parameters.Add("@AdvanceType", model.AdvanceType);
                parameters.Add("@RequestDate", model.RequestDate);
                parameters.Add("@RequiredByDate", model.RequiredByDate);
                parameters.Add("@RequestedAmount", model.RequestedAmount);
                parameters.Add("@MaximumEligibleAmount", model.MaximumEligibleAmount);
                parameters.Add("@NumberOfInstallments", model.NumberOfInstallments);
                parameters.Add("@RepaymentMethod", model.RepaymentMethod);
                parameters.Add("@DeductionStartMonth", model.DeductionStartMonth);
                parameters.Add("@Reason", model.Reason);
                parameters.Add("@PurposeCategory", model.PurposeCategory);
                parameters.Add("@Remarks", model.Remarks);
                parameters.Add("@CreatedBy", model.CreatedBy);
                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SP_SaveEmployeeAdvanceRequest",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Error while saving employee advance request.",
                    ex
                );
            }
        }


        public async Task<IEnumerable<dynamic>> GetEmployeeAdvanceRequests(
        int? employeeId,
int? departmentId,
        string? status,
        DateTime? fromDate,
        DateTime? toDate)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", employeeId);
                parameters.Add("@DepartmentId", departmentId);
                parameters.Add("@Status", status);
                parameters.Add("@FromDate", fromDate);
                parameters.Add("@ToDate", toDate);

                var result = await connection.QueryAsync<dynamic>(
                    "SP_GetEmployeeAdvanceRequests",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Error while getting employee advance requests.",
                    ex
                );
            }
        }


        public async Task<dynamic> UpdateEmployeeAdvanceStatus(
            EmployeeAdvanceStatusModel model)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add(
                    "@AdvanceRequestId",
                    model.AdvanceRequestId
                );

                parameters.Add(
                    "@Status",
                    model.Status
                );

                parameters.Add(
                    "@ModifiedBy",
                    model.ModifiedBy
                );

                parameters.Add(
                    "@Remarks",
                    model.Remarks
                );

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SP_UpdateEmployeeAdvanceStatus",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch
            {
                throw;
            }
        }


        public async Task<object> GetEmployeeLeaveRequestsAsync(
            EmployeeLeaveRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId, DbType.Int32);
            parameters.Add("@CompanyId", request.CompanyId, DbType.Int32);
            parameters.Add("@BranchId", request.BranchId, DbType.Int32);
            parameters.Add("@FromDate", request.FromDate, DbType.Date);
            parameters.Add("@ToDate", request.ToDate, DbType.Date);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_GetEmployeeLeaveRequests",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var status = await multi.ReadFirstOrDefaultAsync<dynamic>();

            var data = (await multi.ReadAsync()).ToList();

            return new
            {
                Status = status?.Status,
                Message = status?.Message,
                Data = data
            };
        }


        public async Task<ApiResponse<dynamic>> UpdateEmployeeShift(
        UpdateEmployeeShiftRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@EmployeeIds", request.EmployeeIds, DbType.String);
                parameters.Add("@ShiftId", request.ShiftId, DbType.Int32);
                parameters.Add("@ModifiedBy", request.ModifiedBy, DbType.Int32);

                var result = (await connection.QueryAsync<dynamic>(
                    "dbo.SP_UpdateEmployeeShift",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 60
                )).ToList();

                if (result.Count == 0)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from stored procedure.",
                        Data = null
                    };
                }

                var response = (IDictionary<string, object>)result[0];

                int status = Convert.ToInt32(response["Status"]);
                string message = Convert.ToString(response["Message"])
                                 ?? "Operation completed.";

                if (status == 0)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = message,
                        Data = null
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = message,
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

        public async Task<ApiResponse<dynamic>> HRApproveRejectLeave(
    HRLeaveApprovalRequest request)
        {
            try
            {
                if (request.LeaveApplicationId <= 0)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Invalid Leave Application Id."
                    };
                }

                if (request.HRUserId <= 0)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Invalid HR User Id."
                    };
                }

                if (!string.Equals(request.HRApproved, "Approved",
                        StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(request.HRApproved, "Rejected",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Status must be Approved or Rejected."
                    };
                }

                request.HRApproved = request.HRApproved.Trim();

                if (request.HRApproved == "Rejected" &&
                    string.IsNullOrWhiteSpace(request.HRApprovalRemarks))
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Rejection reason is required."
                    };
                }

                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@LeaveApplicationId",
                    request.LeaveApplicationId, DbType.Int32);

                parameters.Add("@HRUserId",
                    request.HRUserId, DbType.Int32);

                parameters.Add("@HRApproved",
                    request.HRApproved, DbType.String);

                parameters.Add("@HRApprovalRemarks",
                    string.IsNullOrWhiteSpace(request.HRApprovalRemarks)
                        ? null
                        : request.HRApprovalRemarks.Trim(),
                    DbType.String);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_HR_ApproveRejectLeave",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from database."
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = Convert.ToInt32(result.Status),
                    Message = Convert.ToString(result.Message)
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message
                };
            }
        }


        public async Task<ApiResponse<dynamic>> UpdateUsersRole(
            UpdateUsersRoleRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.EmployeeIds))
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Employee IDs are required."
                    };
                }

                if (request.RoleId <= 0)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Invalid Role ID."
                    };
                }

                if (request.ModifiedBy <= 0)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Invalid ModifiedBy user ID."
                    };
                }

                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add(
                    "@EmployeeIds",
                    request.EmployeeIds,
                    DbType.String
                );

                parameters.Add(
                    "@RoleId",
                    request.RoleId,
                    DbType.Int32
                );

                parameters.Add(
                    "@ModifiedBy",
                    request.ModifiedBy,
                    DbType.Int32
                );

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_UpdateUsersRoleByEmployeeIds",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from database."
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = Convert.ToInt32(result.Status),
                    Message = Convert.ToString(result.Message),
                    Data = result.UpdatedCount
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message
                };
            }
        }
















    }

    internal class EmployeeLeaveRequestResponse
    {
    }
}