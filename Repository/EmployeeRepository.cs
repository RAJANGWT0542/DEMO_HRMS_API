using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Employee;
using HRManagement.API.Models.Leave;
using System.Data;

namespace HRManagement.API.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DapperContext _context;

        public EmployeeRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse> GetEmployees(EmployeeFilterRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@CreatedBy", request.CreatedBy);
            parameter.Add("@CompanyId", request.CompanyId);
            parameter.Add("@BranchId", request.BranchId);
            parameter.Add("@DepartmentId", request.DepartmentId);
            parameter.Add("@DesignationId", request.DesignationId);
            parameter.Add("@FromDate", request.FromDate);
            parameter.Add("@ToDate", request.ToDate);

            var result = await connection.QueryAsync(
                "SP_GetEmployeesApp",
                parameter,
                commandType: CommandType.StoredProcedure);

            return new ApiResponse
            {
                Status = true,
                Message = "Employees fetched successfully.",
                Data = result
            };
        }

        public async Task<ApiResponse<dynamic>> GetEmployeeDetails(EmployeeDetailsRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", request.EmployeeId);
            parameter.Add("@EmployeeCode", request.EmployeeCode);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetEmployeeDetailsApp",
                parameter,
                commandType: CommandType.StoredProcedure);

            var employee = await multi.ReadFirstOrDefaultAsync<dynamic>();

            var addresses = (await multi.ReadAsync<dynamic>()).ToList();

            var emergencyContacts = (await multi.ReadAsync<dynamic>()).ToList();

            var bankDetails = (await multi.ReadAsync<dynamic>()).ToList();

            var documents = (await multi.ReadAsync<dynamic>()).ToList();

            var education = (await multi.ReadAsync<dynamic>()).ToList();

            var experiences = (await multi.ReadAsync<dynamic>()).ToList();

            var familyMembers = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = "Employee details fetched successfully.",
                Data = new
                {
                    Employee = employee,
                    Addresses = addresses,
                    EmergencyContacts = emergencyContacts,
                    BankDetails = bankDetails,
                    Documents = documents,
                    Education = education,
                    Experiences = experiences,
                    FamilyMembers = familyMembers
                }
            };
        }

        public async Task<ApiResponse<dynamic>> GetEmployeeAttendanceDetails(EmployeeDetailsRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", request.EmployeeId);
            parameter.Add("@EmployeeCode", request.EmployeeCode);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetEmployeeAttendanceDetailsApp",
                parameter,
                commandType: CommandType.StoredProcedure);

            var attendance = (await multi.ReadAsync<dynamic>()).ToList();
            var attendanceLogs = (await multi.ReadAsync<dynamic>()).ToList();
            var attendanceRegularization = (await multi.ReadAsync<dynamic>()).ToList();
            var attendanceSummary = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = "Attendance details fetched successfully.",
                Data = new
                {
                    Attendance = attendance,
                    AttendanceLogs = attendanceLogs,
                    AttendanceRegularization = attendanceRegularization,
                    AttendanceSummary = attendanceSummary
                }
            };
        }

        public async Task<ApiResponse<dynamic>> GetAppliedLeaves(GetAppliedLeaveRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", request.EmployeeId);
            parameter.Add("@Status", request.Status);
            parameter.Add("@FromDate", request.FromDate);
            parameter.Add("@ToDate", request.ToDate);

            var result = await connection.QueryAsync<dynamic>(
                "SP_GetAppliedLeavesApp",
                parameter,
                commandType: CommandType.StoredProcedure);

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = "Applied leave fetched successfully.",
                Data = result
            };
        }



        public async Task<ApiResponse<dynamic>> ApplyEmployeeLeave(ApplyLeaveRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", request.EmployeeId);
            parameter.Add("@LeaveTypeId", request.LeaveTypeId);
            parameter.Add("@FromDate", request.FromDate);
            parameter.Add("@ToDate", request.ToDate);
            parameter.Add("@IsHalfDay", request.IsHalfDay);
            parameter.Add("@HalfDaySession", request.HalfDaySession);
            parameter.Add("@Reason", request.Reason);
            parameter.Add("@Attachment", request.Attachment);

            using var multi = await connection.QueryMultipleAsync(
                "SP_ApplyEmployeeLeaveApp",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if ((int)response.Status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response.Message,
                    Data = null
                };
            }

            var leaveDetails = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = leaveDetails
            };
        }


        public async Task<ApiResponse<dynamic>> AllocateEmployeeLeave(AllocateEmployeeLeaveRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", request.EmployeeId);
            parameter.Add("@LeaveTypeId", request.LeaveTypeId);
            parameter.Add("@Year", request.Year);
            parameter.Add("@AllocatedLeaves", request.AllocatedLeaves);
            parameter.Add("@UpdatedBy", request.UpdatedBy);

            using var multi = await connection.QueryMultipleAsync(
                "SP_AllocateEmployeeLeave",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if ((int)response.Status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response.Message,
                    Data = null
                };
            }

            var balance = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = balance
            };
        }

        public async Task<ApiResponse<dynamic>> GetEmployeeLeaveDashboard(GetEmployeeLeaveDashboardRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", request.EmployeeId);
            parameter.Add("@Year", request.Year);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetEmployeeLeaveDashboard",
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

            var leaveDashboard = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = leaveDashboard
            };
        }


        public async Task<ApiResponse<dynamic>> ApproveRejectLeave(ApproveRejectLeaveRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@LeaveApplicationId", request.LeaveApplicationId);
            parameter.Add("@Status", request.Status);
            parameter.Add("@ApprovalRemarks", request.ApprovalRemarks);
            parameter.Add("@ActionBy", request.ActionBy);

            using var multi = await connection.QueryMultipleAsync(
                "SP_ApproveRejectLeaveApp",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || (int)response.Status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "Something went wrong.",
                    Data = null
                };
            }

            var leaveDetails = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = leaveDetails
            };
        }

        public async Task<ApiResponse<dynamic>> GetEmployeeLeaveStatus(GetEmployeeLeaveStatusRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", request.EmployeeId);
            parameter.Add("@Status", request.Status);
            parameter.Add("@FromDate", request.FromDate);
            parameter.Add("@ToDate", request.ToDate);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetEmployeeLeaveStatusApp",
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

            var leaveStatus = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = leaveStatus
            };
        }
    }
}

