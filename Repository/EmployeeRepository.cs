using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models;
using HRManagement.API.Models.AdminHR;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Branch;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Department;
using HRManagement.API.Models.Designation;
using HRManagement.API.Models.Employee;
using HRManagement.API.Models.Leave;
using HRManagement.API.Models.Request;
using HRManagement.API.Models.Requests;
using System.Data;
using System.Globalization;
using System.Text.Json;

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


        public async Task<ApiResponse<dynamic>> GetEmployeeDetails(
            EmployeeDetailsRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", request.EmployeeId);
                parameters.Add("@EmployeeCode", request.EmployeeCode);

                using var multi = await connection.QueryMultipleAsync(
                    "dbo.SP_GetEmployeeDetailsApp",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                // 1. Employee details
                var employee = (await multi.ReadAsync<dynamic>())
                    .FirstOrDefault();

                // 2. Addresses
                var addresses = (await multi.ReadAsync<dynamic>())
                    .ToList();

                // 3. Emergency contacts
                var emergencyContacts = (await multi.ReadAsync<dynamic>())
                    .ToList();

                // 4. Bank details
                var bankDetails = (await multi.ReadAsync<dynamic>())
                    .ToList();

                // 5. Documents
                var documents = (await multi.ReadAsync<dynamic>())
                    .ToList();

                // 6. Education
                var education = (await multi.ReadAsync<dynamic>())
                    .ToList();

                // 7. Experiences
                var experiences = (await multi.ReadAsync<dynamic>())
                    .ToList();

                // 8. Family members
                var familyMembers = (await multi.ReadAsync<dynamic>())
                    .ToList();

                // Employee not found or inactive
                if (employee == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Employee details not found.",
                        Data = null
                    };
                }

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
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Failed to fetch employee details: " + ex.Message,
                    Data = null
                };
            }
        }


        public async Task<ApiResponse<dynamic>> GetEmployeeAttendanceDetails(EmployeeDetailsRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", request.EmployeeId);
            parameter.Add("@EmployeeCode", request.EmployeeCode);
            parameter.Add("@Month", request.Month);
            parameter.Add("@Year", request.Year);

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

            parameter.Add("@CompanyId", request.CompanyId);
            parameter.Add("@BranchId", request.BranchId);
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



        public async Task<ApiResponse<dynamic>> GetEmployeesBranchWise(
    GetEmployeesBranchWiseRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@CompanyId", request.CompanyId);
            parameter.Add("@BranchIds", request.BranchIds);
            parameter.Add("@FromDate", request.FromDate);
            parameter.Add("@ToDate", request.ToDate);
            parameter.Add("@IsActive", request.IsActive);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_GetEmployeesBranchWise",
                parameter,
                commandType: CommandType.StoredProcedure
            );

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

            var employeeRows = await multi.ReadAsync<dynamic>();

            var employees = new List<Dictionary<string, object?>>();

            foreach (var employee in employeeRows)
            {
                var row = (IDictionary<string, object>)employee;

                // Copy Dapper row into a normal dictionary.
                var employeeData = row.ToDictionary(
                    item => item.Key,
                    item => (object?)item.Value,
                    StringComparer.OrdinalIgnoreCase
                );

                // Find the Vaccinations column.
                var vaccinationKey = employeeData.Keys.FirstOrDefault(
                    key => key.Equals(
                        "Vaccinations",
                        StringComparison.OrdinalIgnoreCase
                    )
                );

                object vaccinationsArray = new List<object>();

                if (vaccinationKey != null &&
                    employeeData[vaccinationKey] != null &&
                    employeeData[vaccinationKey] != DBNull.Value)
                {
                    var vaccinationValue = employeeData[vaccinationKey];

                    try
                    {
                        if (vaccinationValue is JsonElement element)
                        {
                            // Handle JSON that is already a JsonElement.
                            if (element.ValueKind == JsonValueKind.Array)
                            {
                                vaccinationsArray = element.Clone();
                            }
                            else if (element.ValueKind == JsonValueKind.String)
                            {
                                var json = element.GetString();

                                vaccinationsArray =
                                    string.IsNullOrWhiteSpace(json)
                                        ? new List<object>()
                                        : JsonDocument.Parse(json).RootElement.Clone();
                            }
                        }
                        else
                        {
                            // SQL Server FOR JSON PATH normally returns a string.
                            var json = vaccinationValue.ToString();
                            if (!string.IsNullOrWhiteSpace(json))
                            {
                                using var document = JsonDocument.Parse(json);

                                if (document.RootElement.ValueKind ==
                                    JsonValueKind.Array)
                                {
                                    vaccinationsArray =
                                        document.RootElement.Clone();
                                }
                            }
                        }
                    }
                    catch (JsonException)
                    {
                        // Keep the response valid if the SQL JSON is malformed.
                        vaccinationsArray = new List<object>();
                    }
                }

                employeeData["Vaccinations"] = vaccinationsArray;

                employees.Add(employeeData);
            }

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = employees
            };
        }


        public async Task<ApiResponse<dynamic>> GetBranchesByCompany(GetBranchesByCompanyRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@CompanyId", request.CompanyId);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetBranchesByCompanyId",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || (int)response.Status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "No branches found.",
                    Data = null
                };
            }

            var branches = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = branches
            };
        }


        public async Task<ApiResponse<dynamic>> GetAttendanceDashboard(GetAttendanceDashboardRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@CompanyId", request.CompanyId);
            parameter.Add("@BranchIds", request.BranchIds);
            parameter.Add("@AttendanceDate", request.AttendanceDate);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetAttendanceDashboardApp",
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

            var dashboard = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = dashboard
            };
        }



        public async Task<ApiResponse<dynamic>> AddEmployee(AddEmployeeRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@UserName", request.UserName);
            parameter.Add("@PasswordHash", request.PasswordHash);
            parameter.Add("@RoleId", request.RoleId);

            parameter.Add("@CompanyId", request.CompanyId);
            parameter.Add("@BranchId", request.BranchId);
            parameter.Add("@DepartmentId", request.DepartmentId);
            parameter.Add("@DesignationId", request.DesignationId);
            parameter.Add("@ShiftId", request.ShiftId);
            parameter.Add("@ReportingManagerId", request.ReportingManagerId);

            parameter.Add("@FirstName", request.FirstName);
            parameter.Add("@MiddleName", request.MiddleName);
            parameter.Add("@LastName", request.LastName);

            parameter.Add("@Gender", request.Gender);
            parameter.Add("@DOB", request.DOB);
            parameter.Add("@MaritalStatus", request.MaritalStatus);
            parameter.Add("@BloodGroup", request.BloodGroup);

            parameter.Add("@Email", request.Email);
            parameter.Add("@PersonalEmail", request.PersonalEmail);

            parameter.Add("@MobileNo", request.MobileNo);
            parameter.Add("@AlternateMobileNo", request.AlternateMobileNo);

            parameter.Add("@JoiningDate", request.JoiningDate);
            parameter.Add("@ConfirmationDate", request.ConfirmationDate);

            parameter.Add("@EmployeeType", request.EmployeeType);
            parameter.Add("@EmploymentStatus", request.EmploymentStatus);

            parameter.Add("@ProfilePhoto", request.ProfilePhoto);
            parameter.Add("@Signature", request.Signature);

            parameter.Add("@AadhaarNo", request.AadhaarNo);
            parameter.Add("@PANNo", request.PANNo);
            parameter.Add("@UANNo", request.UANNo);
            parameter.Add("@PFNo", request.PFNo);
            parameter.Add("@ESICNo", request.ESICNo);

            parameter.Add("@CreatedBy", request.CreatedBy);

            using var multi = await connection.QueryMultipleAsync(
                "SP_AddEmployeeApp",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || (int)response.Status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "Employee creation failed.",
                    Data = null
                };
            }

            var employee = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = employee
            };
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

            var data = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = data
            };
        }



        public async Task<ApiResponse<dynamic>> GetDepartments(GetDepartmentsRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@CompanyId", request.CompanyId);
            parameter.Add("@BranchId", request.BranchId);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetDepartments",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || (int)response.Status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "No department found.",
                    Data = null
                };
            }

            var departments = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = departments
            };
        }


        public async Task<ApiResponse<dynamic>> GetDesignations(GetDesignationsRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();
            parameter.Add("@DepartmentId", request.DepartmentId);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetDesignations",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || (int)response.Status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "No designation found.",
                    Data = null
                };
            }

            var designations = (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = designations
            };
        }




        public async Task<ApiResponse<dynamic>> UpdateEmployeeAddress(UpdateEmployeeAddressRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", request.EmployeeId);
            parameter.Add("@AddressType", request.AddressType);
            parameter.Add("@AddressLine1", request.AddressLine1);
            parameter.Add("@AddressLine2", request.AddressLine2);
            parameter.Add("@City", request.City);
            parameter.Add("@State", request.State);
            parameter.Add("@Country", request.Country);
            parameter.Add("@PinCode", request.PinCode);
            parameter.Add("@PostOfficeName", request.PostOfficeName);
            parameter.Add("@Latitude", request.Latitude);
            parameter.Add("@Longitude", request.Longitude);

            using var multi = await connection.QueryMultipleAsync(
                "SP_UpdateEmployeeAddressApp",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || Convert.ToInt32(response.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "Unable to update address.",
                    Data = null
                };
            }

            var address = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = address
            };
        }



        public async Task<ApiResponse<dynamic>> UpdateEmployeeBankDetails(UpdateEmployeeBankDetailsRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", request.EmployeeId);
            parameter.Add("@BankName", request.BankName);
            parameter.Add("@BranchName", request.BranchName);
            parameter.Add("@AccountHolderName", request.AccountHolderName);
            parameter.Add("@AccountNumber", request.AccountNumber);
            parameter.Add("@IFSCCode", request.IFSCCode);
            parameter.Add("@AccountType", request.AccountType);
            parameter.Add("@UPIId", request.UPIId);
            parameter.Add("@IsSalaryAccount", request.IsSalaryAccount);
            parameter.Add("@ModifiedBy", request.ModifiedBy);

            using var multi = await connection.QueryMultipleAsync(
                "SP_UpdateEmployeeBankDetailsApp",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || Convert.ToInt32(response.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ?? "Unable to update bank details.",
                    Data = null
                };
            }

            var bankDetails = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = response.Message,
                Data = bankDetails
            };
        }






        public async Task<ApiResponse> InsertEmployeeEducation(
        InsertEmployeeEducationRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@Qualification", request.Qualification);
            parameters.Add("@InstituteName", request.InstituteName);
            parameters.Add("@University", request.University);
            parameters.Add("@PassingYear", request.PassingYear);
            parameters.Add("@Percentage", request.Percentage);
            parameters.Add("@Grade", request.Grade);
            parameters.Add("@CertificatePath", request.CertificatePath);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@CreatedBy", request.CreatedBy);

            using var multi = await connection.QueryMultipleAsync(
                "SP_InsertEmployeeEducationApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null || Convert.ToInt32(response.Status) == 0)
            {
                return new ApiResponse
                {
                    Status = false,
                    Message = response?.Message ??
                              "Unable to add employee education.",
                    Data = null
                };
            }

            var education = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse
            {
                Status = true,
                Message = Convert.ToString(response.Message),
                Data = education
            };
        }


        public async Task<ApiResponse> GetEmployeeEducation(
        GetEmployeeEducationRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);

            var education = (await connection.QueryAsync<dynamic>(
                "S_GetEmployeeEducation",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            return new ApiResponse
            {
                Status = true,
                Message = education.Count > 0
                    ? "Employee education fetched successfully."
                    : "No education details found.",
                Data = education
            };
        }



        public async Task<ApiResponse> AddEmployeeDocument(
        AddEmployeeDocumentRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@DocumentType", request.DocumentType);
            parameters.Add("@DocumentNumber", request.DocumentNumber);
            parameters.Add("@FileName", request.FileName);
            parameters.Add("@FilePath", request.FilePath);
            parameters.Add("@ExpiryDate", request.ExpiryDate);
            parameters.Add("@Remarks", request.Remarks);
            parameters.Add("@IsVerified", request.IsVerified);
            parameters.Add("@CreatedBy", request.CreatedBy);

            var documentId = await connection.ExecuteScalarAsync<int>(
                "S_AddEmployeeDocumentApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return new ApiResponse
            {
                Status = true,
                Message = "Employee document added successfully.",
                Data = new
                {
                    DocumentId = documentId
                }
            };
        }



        public async Task<ApiResponse> GetEmployeeDocuments(
        GetEmployeeDocumentsRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);

            var documents = (await connection.QueryAsync<dynamic>(
                "S_GetEmployeeDocumentsApp",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            return new ApiResponse
            {
                Status = true,
                Message = documents.Count > 0
                    ? "Employee documents fetched successfully."
                    : "No documents found.",
                Data = documents
            };
        }




        public async Task<ApiResponse> SaveEmployeeBankDetails(
    SaveEmployeeBankDetailsRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@BankName", request.BankName);
            parameters.Add("@BranchName", request.BranchName);
            parameters.Add("@AccountHolderName", request.AccountHolderName);
            parameters.Add("@AccountNumber", request.AccountNumber);
            parameters.Add("@IFSCCode", request.IFSCCode);
            parameters.Add("@AccountType", request.AccountType);
            parameters.Add("@UPIId", request.UPIId);
            parameters.Add("@IsSalaryAccount", request.IsSalaryAccount);
            parameters.Add("@CreatedBy", request.CreatedBy);

            using var multi = await connection.QueryMultipleAsync(
                "SP_SaveEmployeeBankDetailsApp",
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
                    Message = response?.Message ??
                              "Unable to save employee bank details.",
                    Data = null
                };
            }

            // Second result: Bank details
            var bankDetails = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse
            {
                Status = true,
                Message = Convert.ToString(response.Message),
                Data = bankDetails
            };
        }


        public async Task<ApiResponse> GetEmployeeBankDetails(
    int employeeId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", employeeId);

            var bankDetails = (await connection.QueryAsync<dynamic>(
                "SP_GetEmployeeBankDetailsApp",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            return new ApiResponse
            {
                Status = true,
                Message = bankDetails.Count > 0
                    ? "Employee bank details fetched successfully."
                    : "No bank details found.",
                Data = bankDetails
            };
        }



        public async Task<ApiResponse<dynamic>> GetEmployeesByBranchIds(
    GetEmployeesByBranchIdsRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@BranchIds",
                request.BranchIds,
                DbType.String
            );

            // Do not need to pass Year.
            // SQL automatically uses current Indian year.

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetEmployeesByBranchIds",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // =========================================================
            // RESULT SET 1 - Status
            // =========================================================

            var response =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null ||
                Convert.ToInt32(response.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = response?.Message ??
                              "Unable to fetch employees.",
                    Data = null
                };
            }


            // =========================================================
            // RESULT SET 2 - Employees
            // =========================================================

            var employees =
                (await multi.ReadAsync<dynamic>())
                .ToList();


            // =========================================================
            // RESULT SET 3 - Leave Details
            // =========================================================

            var leaveDetails =
                (await multi.ReadAsync<dynamic>())
                .ToList();


            // =========================================================
            // Attach LeaveDetails to each employee
            // =========================================================

            var employeeList = employees
                .Select(employee =>
                {
                    int employeeId =
                        Convert.ToInt32(employee.EmployeeId);

                    var employeeLeaves = leaveDetails
                        .Where(leave =>
                            Convert.ToInt32(leave.EmployeeId)
                            == employeeId)
                        .ToList();

                    return new
                    {
                        employee.EmployeeId,
                        employee.EmployeeCode,
                        employee.UserId,

                        employee.CompanyId,
                        employee.CompanyName,

                        employee.BranchId,
                        employee.BranchName,

                        employee.DepartmentId,
                        employee.DepartmentName,

                        employee.DesignationId,
                        employee.DesignationName,

                        employee.ShiftId,
                        employee.ShiftName,

                        employee.ReportingManagerId,
                        employee.ReportingManagerCode,
                        employee.ReportingManagerName,

                        employee.FirstName,
                        employee.MiddleName,
                        employee.LastName,
                        employee.EmployeeName,

                        employee.Gender,
                        employee.DOB,
                        employee.MaritalStatus,
                        employee.BloodGroup,

                        employee.OfficialEmail,
                        employee.PersonalEmail,

                        employee.MobileNo,
                        employee.AlternateMobileNo,

                        employee.JoiningDate,
                        employee.ConfirmationDate,

                        employee.EmployeeType,
                        employee.EmploymentStatus,

                        employee.ProfilePhoto,
                        employee.Signature,

                        employee.AadhaarNo,
                        employee.PANNo,
                        employee.UANNo,
                        employee.PFNo,
                        employee.ESICNo,

                        employee.EmployeeIsActive,

                        employee.LoginUserId,
                        employee.UserName,
                        employee.UserEmail,

                        employee.RoleId,
                        employee.IsFirstLogin,
                        employee.UserIsActive,

                        employee.LastLogin,
                        employee.PasswordChangedDate,

                        employee.RoleName,
                        employee.RoleDescription,

                        employee.CreatedBy,
                        employee.CreatedDate,
                        employee.ModifiedBy,
                        employee.ModifiedDate,

                        // =============================================
                        // Leave Details
                        // =============================================
                        LeaveDetails = employeeLeaves
                    };
                })
                .ToList();


            // =========================================================
            // Final Response
            // =========================================================

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = Convert.ToString(response.Message),
                Data = employeeList
            };
        }


        public async Task<object> GetEmployeeUpdatePermissions(
        GetEmployeeUpdatePermissionsRequest request)
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetEmployeeUpdatePermissions",
                new
                {
                    EmployeeId = request.EmployeeId
                },
                commandType: CommandType.StoredProcedure
            );

            // Result 1
            var response = await multi.ReadFirstOrDefaultAsync();

            if (response == null)
            {
                return new
                {
                    Status = 0,
                    Message = "Unable to fetch employee update permissions.",
                    Data = (object?)null
                };
            }

            // Result 2
            var data = await multi.ReadFirstOrDefaultAsync();

            return new
            {
                Status = response.Status,
                Message = response.Message,
                Data = data
            };
        }


        public async Task<object> UpdateEmployeeUpdatePermission(
    UpdateEmployeeUpdatePermissionRequest request)
        {
            using var connection = _context.CreateConnection();

            // Validate enum value
            if (!Enum.IsDefined(
                typeof(EmployeeUpdatePermissionType),
                request.Type))
            {
                return new
                {
                    Status = 0,
                    Message = "Invalid Type. Use Address, Bank or Document.",
                    Data = (object?)null
                };
            }

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_UpdateEmployeeUpdatePermission",
                new
                {
                    EmployeeId = request.EmployeeId,

                    // 0 = Address
                    // 1 = Bank
                    // 2 = Document
                    Type = (int)request.Type,

                    IsEmployeeUpdateAllowed =
                        request.IsEmployeeUpdateAllowed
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
                    Message = "Unable to update employee permission.",
                    Data = (object?)null
                };
            }

            // Result 2: Updated permission
            var data = await multi.ReadFirstOrDefaultAsync();

            return new
            {
                Status = response.Status,
                Message = response.Message,
                Data = data
            };
        }


        public async Task<object> InsertEmployeeSalaryStructure(
        InsertEmployeeSalaryStructureRequest request)
        {
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_InsertEmployeeSalaryStructureApp",
                new
                {
                    EmployeeId = request.EmployeeId,
                    BasicSalary = request.BasicSalary,
                    HRA = request.HRA,
                    TA = request.TA,
                    DA = request.DA,
                    ConveyanceAllowance = request.ConveyanceAllowance,
                    MedicalAllowance = request.MedicalAllowance,
                    SpecialAllowance = request.SpecialAllowance,
                    OtherAllowance = request.OtherAllowance,

                    PFEmployee = request.PFEmployee,
                    ESICEmployee = request.ESICEmployee,
                    ProfessionalTax = request.ProfessionalTax,
                    TDS = request.TDS,
                    OtherDeduction = request.OtherDeduction,

                    EffectiveFrom = request.EffectiveFrom,

                    // New
                    AnnualCTC = request.AnnualCTC,

                    CreatedBy = request.CreatedBy
                },
                commandType: CommandType.StoredProcedure
            );

            // Read Result Set 1
            var responseList = (await multi.ReadAsync<dynamic>()).ToList();

            var response = responseList.FirstOrDefault();

            if (response == null)
            {
                return new
                {
                    Status = 0,
                    Message = "Unable to create employee salary structure.",
                    Data = (object?)null
                };
            }

            // Read Result Set 2
            var dataList = (await multi.ReadAsync<dynamic>()).ToList();

            var data = dataList.FirstOrDefault();

            return new
            {
                Status = Convert.ToInt32(response.Status),
                Message = Convert.ToString(response.Message),
                Data = data
            };
        }


        public async Task<object> GetEmployeeSalaryStructure(int employeeId)
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_GetEmployeeSalaryStructureApp",
                new
                {
                    EmployeeId = employeeId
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
                    Message = "Unable to fetch employee salary.",
                    Data = (object?)null
                };
            }

            // Result 2: Salary Details
            var data = await multi.ReadAsync();

            return new
            {
                Status = response.Status,
                Message = response.Message,
                Data = data
            };
        }

        public async Task<object> GenerateMonthlySalary(
        GenerateMonthlySalaryRequest request)
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "dbo.GetEmployeeSalaryStructure",
                new
                {
                    SalaryMonth = request.SalaryMonth,
                    SalaryYear = request.SalaryYear,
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
                    Message = "Unable to generate monthly salary.",
                    Data = (object?)null
                };
            }

            // Result 2: Generated salary records
            var data = await multi.ReadAsync();

            return new
            {
                Status = response.Status,
                Message = response.Message,
                Data = data
            };
        }




        public async Task<object> GetEmployeeSalaryMonthWise(
        GetEmployeeSalaryMonthWiseRequest request)
        {
            using var connection = _context.CreateConnection();

            var data = await connection.QueryAsync(
                "S_GetEmployeeSalaryMonthWise",
                new
                {
                    SalaryMonth = request.SalaryMonth,
                    SalaryYear = request.SalaryYear,
                    EmployeeId = request.EmployeeId
                },
                commandType: CommandType.StoredProcedure
            );

            var result = data.ToList();

            if (!result.Any())
            {
                return new
                {
                    Status = 0,
                    Message = "No salary found for the selected month and year.",
                    Data = new List<object>()
                };
            }

            return new
            {
                Status = 1,
                Message = "Employee salary fetched successfully.",
                Data = result
            };
        }



        public async Task<string?> GenerateSalarySlip(
        SalarySlipRequest request)
        {
            using var connection = _context.CreateConnection();

            var salary = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "S_GetEmployeeSalaryMonthWise",
                new
                {
                    SalaryMonth = request.SalaryMonth,
                    SalaryYear = request.SalaryYear,
                    EmployeeId = request.EmployeeId
                },
                commandType: CommandType.StoredProcedure
            );

            if (salary == null)
            {
                return null;
            }

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Templates",
                "SalarySlip.html"
            );

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException(
                    "Salary slip template not found.",
                    templatePath
                );
            }

            var html = await File.ReadAllTextAsync(templatePath);

            html = html
                .Replace("{{SalaryId}}", Convert.ToString(salary.SalaryId) ?? "")
                .Replace("{{EmployeeId}}", Convert.ToString(salary.EmployeeId) ?? "")
                .Replace("{{EmployeeCode}}", Convert.ToString(salary.EmployeeCode) ?? "")
                .Replace("{{EmployeeName}}", Convert.ToString(salary.EmployeeName) ?? "")
                .Replace("{{CompanyName}}", Convert.ToString(salary.CompanyName) ?? "")
                .Replace("{{BranchName}}", Convert.ToString(salary.BranchName) ?? "")

                .Replace("{{SalaryMonth}}", Convert.ToString(salary.SalaryMonth) ?? "")
                .Replace("{{SalaryMonthName}}", Convert.ToString(salary.SalaryMonthName) ?? "")
                .Replace("{{SalaryYear}}", Convert.ToString(salary.SalaryYear) ?? "")
                .Replace("{{SalaryPeriod}}", Convert.ToString(salary.SalaryPeriod) ?? "")

                .Replace("{{WorkingDays}}", Convert.ToString(salary.WorkingDays) ?? "0")
                .Replace("{{PresentDays}}", Convert.ToString(salary.PresentDays) ?? "0")
                .Replace("{{PaidLeaveDays}}", Convert.ToString(salary.PaidLeaveDays) ?? "0")
                .Replace("{{UnpaidLeaveDays}}", Convert.ToString(salary.UnpaidLeaveDays) ?? "0")
                .Replace("{{AbsentDays}}", Convert.ToString(salary.AbsentDays) ?? "0")
                .Replace("{{PayableDays}}", Convert.ToString(salary.PayableDays) ?? "0")

                .Replace("{{BasicSalary}}", FormatAmount(salary.BasicSalary))
                .Replace("{{HRA}}", FormatAmount(salary.HRA))
                .Replace("{{TA}}", FormatAmount(salary.TA))
                .Replace("{{DA}}", FormatAmount(salary.DA))
                .Replace("{{ConveyanceAllowance}}", FormatAmount(salary.ConveyanceAllowance))
                .Replace("{{MedicalAllowance}}", FormatAmount(salary.MedicalAllowance))
                .Replace("{{SpecialAllowance}}", FormatAmount(salary.SpecialAllowance))
                .Replace("{{OtherAllowance}}", FormatAmount(salary.OtherAllowance))

                .Replace("{{GrossSalary}}", FormatAmount(salary.GrossSalary))

                .Replace("{{PFEmployee}}", FormatAmount(salary.PFEmployee))
                .Replace("{{ESICEmployee}}", FormatAmount(salary.ESICEmployee))
                .Replace("{{ProfessionalTax}}", FormatAmount(salary.ProfessionalTax))
                .Replace("{{TDS}}", FormatAmount(salary.TDS))
                .Replace("{{OtherDeduction}}", FormatAmount(salary.OtherDeduction))

                .Replace("{{TotalDeduction}}", FormatAmount(salary.TotalDeduction))
                .Replace("{{NetSalary}}", FormatAmount(salary.NetSalary))

                .Replace(
                    "{{PaymentStatus}}",
                    Convert.ToString(salary.PaymentStatus) ?? "Pending"
                )

                .Replace(
                    "{{GeneratedDate}}",
                    FormatDate(salary.GeneratedDate)
                )

                .Replace(
                    "{{NetSalaryInWords}}",
                    NumberToWords(
                        ParseDecimal((object?)salary.NetSalary)
                    )
                );

            return html;
        }

        public async Task<string?> GenerateEmployeeSalaryMonthWiseSlip(
        GetEmployeeSalaryMonthWiseRequest request)
        {
            if (!request.EmployeeId.HasValue || request.EmployeeId.Value <= 0)
            {
                return null;
            }

            using var connection = _context.CreateConnection();

            var salary = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "S_GetEmployeeSalaryMonthWise",
                new
                {
                    SalaryMonth = request.SalaryMonth,
                    SalaryYear = request.SalaryYear,
                    EmployeeId = request.EmployeeId.Value
                },
                commandType: CommandType.StoredProcedure
            );

            if (salary == null)
            {
                return null;
            }

            var empSql = @"
                SELECT 
                    E.EmployeeId,
                    E.EmployeeCode,
                    CONCAT(E.FirstName, ' ', ISNULL(E.MiddleName + ' ', ''), E.LastName) AS EmployeeName,
                    E.JoiningDate,
                    E.PANNo,
                    E.AadhaarNo,
                    E.UANNo,
                    E.ESICNo,
                    E.Gender,
                    E.EmployeeType,
                    D.DepartmentName,
                    DG.DesignationName,
                    B.BranchName,
                    S.ShiftName,
                    BK.AccountNumber,
                    BK.BankName,
                    EFM.MemberName AS FatherName,
                    C.CompanyName,
                    C.AddressLine1 AS CompAddress1,
                    C.AddressLine2 AS CompAddress2,
                    C.City AS CompCity,
                    C.State AS CompState,
                    C.PinCode AS CompPin,
                    C.PhoneNo AS CompPhone,
                    C.Email AS CompEmail,
                    C.Website AS CompWebsite,
                    CONCAT(EA.AddressLine1, 
                           CASE WHEN EA.AddressLine2 IS NOT NULL AND EA.AddressLine2 <> '' THEN ', ' + EA.AddressLine2 ELSE '' END,
                           CASE WHEN EA.City IS NOT NULL AND EA.City <> '' THEN ', ' + EA.City ELSE '' END,
                           CASE WHEN EA.State IS NOT NULL AND EA.State <> '' THEN ', ' + EA.State ELSE '' END,
                           CASE WHEN EA.PinCode IS NOT NULL AND EA.PinCode <> '' THEN ' - ' + EA.PinCode ELSE '' END
                    ) AS PermanentAddress
                FROM dbo.Employees E
                LEFT JOIN dbo.Company C ON C.CompanyId = E.CompanyId
                LEFT JOIN dbo.Departments D ON D.DepartmentId = E.DepartmentId
                LEFT JOIN dbo.Designations DG ON DG.DesignationId = E.DesignationId
                LEFT JOIN dbo.Branches B ON B.BranchId = E.BranchId
                LEFT JOIN dbo.Shifts S ON S.ShiftId = E.ShiftId
                LEFT JOIN dbo.EmployeeBankDetailsApp BK ON BK.EmployeeId = E.EmployeeId AND BK.IsActive = 1
                LEFT JOIN dbo.EmployeeFamilyMembersApp EFM ON EFM.EmployeeId = E.EmployeeId AND EFM.Relationship = 'Father'
                LEFT JOIN dbo.EmployeeAddressesApp EA ON EA.EmployeeId = E.EmployeeId AND EA.AddressType = 'Permanent'
                WHERE E.EmployeeId = @EmployeeId;";

            var emp = await connection.QueryFirstOrDefaultAsync<dynamic>(
                empSql,
                new { EmployeeId = request.EmployeeId.Value }
            );

            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Templates",
                "PaySlipTemplate.html"
            );

            if (!File.Exists(templatePath))
            {
                templatePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Templates",
                    "PaySlipTemplate.html"
                );
            }

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException(
                    "Pay slip template not found.",
                    templatePath
                );
            }

            var html = await File.ReadAllTextAsync(templatePath);

            // Company Header
            string companyName = Convert.ToString(emp?.CompanyName) ?? Convert.ToString(salary.CompanyName) ?? "SAG INFOTECH PVT LTD";
            if (string.IsNullOrWhiteSpace(companyName)) companyName = "SAG INFOTECH PVT LTD";

            string compAddress1 = Convert.ToString(emp?.CompAddress1) ?? "";
            string compAddress2 = Convert.ToString(emp?.CompAddress2) ?? "";
            string compCity = Convert.ToString(emp?.CompCity) ?? "";
            string compState = Convert.ToString(emp?.CompState) ?? "";
            string compPin = Convert.ToString(emp?.CompPin) ?? "";

            string companyAddress = "";
            var addrParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(compAddress1)) addrParts.Add(compAddress1);
            if (!string.IsNullOrWhiteSpace(compAddress2)) addrParts.Add(compAddress2);
            var cityPin = string.Join(" - ", new[] { compCity, compPin }.Where(s => !string.IsNullOrWhiteSpace(s)));
            if (!string.IsNullOrWhiteSpace(cityPin)) addrParts.Add(cityPin);
            if (addrParts.Count > 0)
            {
                companyAddress = string.Join(", ", addrParts);
                if (!string.IsNullOrWhiteSpace(compState)) companyAddress += "<br />" + compState;
            }
            else
            {
                companyAddress = "468, BASEMENT, ACHARYA KRIPLANI MARG, BEES DUKAN, JAIPUR-302004<br />HARYANA";
            }

            string compPhone = Convert.ToString(emp?.CompPhone) ?? "0141-3225005";
            string compEmail = Convert.ToString(emp?.CompEmail) ?? "info@saginfotech.com";
            string compWeb = Convert.ToString(emp?.CompWebsite) ?? "www.saginfotech.com";
            string companyContact = $"Phone : {compPhone} &nbsp;&nbsp; e-Mail : {compEmail}<br />Web-Site : {compWeb}";

            int salaryYear = ParseInt((object?)salary.SalaryYear, request.SalaryYear);
            int salaryMonth = ParseInt((object?)salary.SalaryMonth, request.SalaryMonth);
            if (salaryYear < 2000) salaryYear = request.SalaryYear;
            if (salaryMonth < 1 || salaryMonth > 12) salaryMonth = request.SalaryMonth;
            int monthDays = DateTime.DaysInMonth(salaryYear, salaryMonth);

            string salaryMonthName = Convert.ToString((object?)salary.SalaryMonthName)?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(salaryMonthName) && salaryMonth >= 1 && salaryMonth <= 12)
            {
                salaryMonthName = new DateTime(salaryYear, salaryMonth, 1).ToString("MMMM");
            }
            string salaryPeriod = Convert.ToString((object?)salary.SalaryPeriod)?.Trim() ?? $"{salaryMonthName} {salaryYear}".Trim();

            decimal payableDays = ParseDecimal((object?)salary.PayableDays);
            if (payableDays <= 0) payableDays = monthDays;

            decimal unpaidLeaveDays = ParseDecimal((object?)salary.UnpaidLeaveDays);
            int weeklyOff = 0;

            // Earnings and Deductions Rows
            var earningsList = new List<(string Name, decimal Amount)>();
            void AddEarning(string name, object? val)
            {
                decimal amt = ParseDecimal(val);
                if (amt > 0)
                    earningsList.Add((name, amt));
            }

            AddEarning("BASIC SALARY", (object?)salary.BasicSalary);
            AddEarning("HRA", (object?)salary.HRA);
            AddEarning("DA", (object?)salary.DA);
            AddEarning("TRANSPORT ALLOWANCE", (object?)salary.TA);
            AddEarning("CONVEYANCE ALLOWANCE", (object?)salary.ConveyanceAllowance);
            AddEarning("MEDICAL ALLOWANCE", (object?)salary.MedicalAllowance);
            AddEarning("SPECIAL ALLOWANCE", (object?)salary.SpecialAllowance);
            AddEarning("VARIOUS ALLOWANCE", (object?)salary.OtherAllowance);
            AddEarning("OVERTIME", (object?)salary.OvertimeAmount);

            var deductionsList = new List<(string Name, decimal Amount)>();
            void AddDeduction(string name, object? val)
            {
                decimal amt = ParseDecimal(val);
                if (amt > 0)
                    deductionsList.Add((name, amt));
            }

            AddDeduction("PF", (object?)salary.PFEmployee);
            AddDeduction("ESIC", (object?)salary.ESICEmployee);
            AddDeduction("PROFESSIONAL TAX", (object?)salary.ProfessionalTax);
            AddDeduction("TDS", (object?)salary.TDS);
            AddDeduction("OTHER DEDUCTION", (object?)salary.OtherDeduction);

            int maxRowCount = Math.Max(earningsList.Count, deductionsList.Count);

            var rowsSb = new System.Text.StringBuilder();
            for (int i = 0; i < maxRowCount; i++)
            {
                var earn = i < earningsList.Count ? earningsList[i] : ((string Name, decimal Amount)?)null;
                var ded = i < deductionsList.Count ? deductionsList[i] : ((string Name, decimal Amount)?)null;

                rowsSb.AppendLine("        <tr>");
                rowsSb.AppendLine($"          <td>{(earn.HasValue ? earn.Value.Name : "&nbsp;")}</td>");
                rowsSb.AppendLine($"          <td class=\"right\">{(earn.HasValue ? earn.Value.Amount.ToString("N2") : "&nbsp;")}</td>");
                rowsSb.AppendLine($"          <td>{(ded.HasValue ? ded.Value.Name : "&nbsp;")}</td>");
                rowsSb.AppendLine($"          <td class=\"right\">{(ded.HasValue ? ded.Value.Amount.ToString("N2") : "&nbsp;")}</td>");
                rowsSb.AppendLine("        </tr>");
            }

            decimal grossEarnings = ParseDecimal((object?)salary.GrossSalary);
            decimal overtime = ParseDecimal((object?)salary.OvertimeAmount);
            decimal totalEarnings = grossEarnings + overtime;

            decimal totalDeductions = ParseDecimal((object?)salary.TotalDeduction);

            decimal netSalary = ParseDecimal((object?)salary.NetSalary);

            decimal pfAmount = ParseDecimal((object?)salary.PFEmployee);
            decimal esicAmount = ParseDecimal((object?)salary.ESICEmployee);

            decimal totalCTC = totalEarnings + pfAmount + esicAmount;

            string employeeCode = Convert.ToString((object?)emp?.EmployeeCode ?? (object?)salary.EmployeeCode) ?? "";
            string employeeName = Convert.ToString((object?)emp?.EmployeeName ?? (object?)salary.EmployeeName) ?? "";

            string category = Convert.ToString((object?)emp?.EmployeeType) ?? "UNIVERSAL";
            if (string.Equals(category, "Prmanent", StringComparison.OrdinalIgnoreCase))
                category = "Permanent";

            string netPayInWords = NumberToWords(netSalary);
            if (!string.IsNullOrWhiteSpace(netPayInWords) && !netPayInWords.EndsWith("Only", StringComparison.OrdinalIgnoreCase))
                netPayInWords += " Only";

            string totalCTCInWords = NumberToWords(totalCTC);
            if (!string.IsNullOrWhiteSpace(totalCTCInWords) && !totalCTCInWords.EndsWith("Only", StringComparison.OrdinalIgnoreCase))
                totalCTCInWords += " Only";

            html = html
                .Replace("{{CompanyName}}", companyName)
                .Replace("{{CompanyAddress}}", companyAddress)
                .Replace("{{CompanyContact}}", companyContact)

                .Replace("{{SalaryMonthName}}", salaryMonthName)
                .Replace("{{SalaryYear}}", salaryYear.ToString())
                .Replace("{{SalaryMonth}}", salaryMonth.ToString())
                .Replace("{{SalaryPeriod}}", salaryPeriod)

                .Replace("{{EmployeeName}}", employeeName)
                .Replace("{{EmployeeCode}}", employeeCode)
                .Replace("{{FatherName}}", Convert.ToString((object?)emp?.FatherName) ?? "")
                .Replace("{{DOJ}}", FormatDate((object?)emp?.JoiningDate))
                .Replace("{{PAN}}", Convert.ToString((object?)emp?.PANNo) ?? "")
                .Replace("{{BankAccountNo}}", Convert.ToString((object?)emp?.AccountNumber) ?? "")
                .Replace("{{ESIAcNo}}", string.IsNullOrWhiteSpace(Convert.ToString((object?)emp?.ESICNo)) ? "N.A." : Convert.ToString((object?)emp?.ESICNo))
                .Replace("{{BranchName}}", Convert.ToString((object?)emp?.BranchName ?? (object?)salary.BranchName) ?? "")
                .Replace("{{DepartmentName}}", Convert.ToString((object?)emp?.DepartmentName) ?? "")
                .Replace("{{DesignationName}}", Convert.ToString((object?)emp?.DesignationName) ?? "")
                .Replace("{{Category}}", category)
                .Replace("{{Scale}}", "A")
                .Replace("{{BankName}}", Convert.ToString((object?)emp?.BankName) ?? "")
                .Replace("{{PayMode}}", !string.IsNullOrWhiteSpace(Convert.ToString((object?)emp?.AccountNumber)) && !Convert.ToString((object?)emp?.AccountNumber)!.Equals("Not Provided", StringComparison.OrdinalIgnoreCase) ? "TRANSFER" : "TRANSFER")
                .Replace("{{Gender}}", Convert.ToString((object?)emp?.Gender)?.ToUpper() ?? "")
                .Replace("{{PermanentAddress}}", Convert.ToString((object?)emp?.PermanentAddress) ?? "")
                .Replace("{{ShiftName}}", Convert.ToString((object?)emp?.ShiftName) ?? "")
                .Replace("{{WorkLocation}}", Convert.ToString((object?)emp?.BranchName ?? (object?)emp?.CompCity) ?? "")
                .Replace("{{UAN}}", Convert.ToString((object?)emp?.UANNo) ?? "")
                .Replace("{{AadharNo}}", Convert.ToString((object?)emp?.AadhaarNo) ?? "")

                .Replace("{{MonthDays}}", monthDays.ToString())
                .Replace("{{TotalPaidDays}}", payableDays.ToString("0.##"))
                .Replace("{{WeeklyOff}}", weeklyOff.ToString())
                .Replace("{{MaxPayableDays}}", payableDays.ToString("0.##"))
                .Replace("{{LWP}}", unpaidLeaveDays.ToString("0.##"))
                .Replace("{{NetPaidDays}}", payableDays.ToString("0.##"))

                .Replace("{{EarningsDeductionsRows}}", rowsSb.ToString().TrimEnd())
                .Replace("{{TotalEarnings}}", totalEarnings.ToString("N2"))
                .Replace("{{TotalDeductions}}", totalDeductions.ToString("N2"))

                .Replace("{{NetPay}}", netSalary.ToString("N2"))
                .Replace("{{NetPayInWords}}", netPayInWords)

                .Replace("{{GrossEarning}}", totalEarnings.ToString("N2"))
                .Replace("{{EmployerPF}}", pfAmount > 0 ? pfAmount.ToString("N2") : "Nil")
                .Replace("{{PensionFund}}", "Nil")
                .Replace("{{ProvidentFund}}", pfAmount > 0 ? pfAmount.ToString("N2") : "Nil")
                .Replace("{{EmployerESI}}", esicAmount > 0 ? esicAmount.ToString("N2") : "Nil")
                .Replace("{{TotalCTC}}", totalCTC.ToString("N2"))
                .Replace("{{TotalCTCInWords}}", totalCTCInWords);

            return html;
        }

        private static decimal ParseDecimal(object? value)
        {
            if (value == null || value == DBNull.Value)
                return 0m;

            if (value is decimal d)
                return d;

            if (value is int i)
                return i;

            if (value is long l)
                return l;

            if (value is double dbl)
                return (decimal)dbl;

            if (value is float f)
                return (decimal)f;

            string? str = Convert.ToString(value)?.Trim();
            if (string.IsNullOrEmpty(str))
                return 0m;

            if (decimal.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsed))
                return parsed;

            if (decimal.TryParse(str, out parsed))
                return parsed;

            return 0m;
        }

        private static int ParseInt(object? value, int defaultValue = 0)
        {
            if (value == null || value == DBNull.Value)
                return defaultValue;

            if (value is int i)
                return i;

            if (value is long l)
                return (int)l;

            if (value is decimal d)
                return (int)d;

            if (value is double dbl)
                return (int)dbl;

            string? str = Convert.ToString(value)?.Trim();
            if (string.IsNullOrEmpty(str))
                return defaultValue;

            if (int.TryParse(str, out int parsed))
                return parsed;

            return defaultValue;
        }

        private static string FormatAmount(object? amount)
        {
            return ParseDecimal(amount).ToString("N2");
        }

        private static string FormatDate(object? date)
        {
            if (date == null || date == DBNull.Value)
                return "";

            if (date is DateTime dt)
                return dt.ToString("dd-MM-yyyy");

            string? dateStr = Convert.ToString(date)?.Trim();
            if (string.IsNullOrWhiteSpace(dateStr))
                return "";

            if (DateTime.TryParse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                return parsedDate.ToString("dd-MM-yyyy");

            if (DateTime.TryParse(dateStr, out parsedDate))
                return parsedDate.ToString("dd-MM-yyyy");

            return "";
        }

        private string NumberToWords(decimal number)
        {
            if (number == 0)
                return "Zero";

            string[] ones = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };
            string[] tens = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
            string[] scales = { "", "Thousand", "Million", "Billion", "Trillion" };

            long integerPart = (long)number;
            decimal fractionalPart = number - integerPart;

            string words = "";

            if (integerPart == 0)
                words = "Zero";
            else
            {
                int scaleIndex = 0;
                while (integerPart > 0)
                {
                    int groupValue = (int)(integerPart % 1000);
                    if (groupValue > 0)
                    {
                        words = ConvertGroupToWords(groupValue, ones, tens) +
                                (scaleIndex > 0 ? " " + scales[scaleIndex] : "") +
                                (words.Length > 0 ? " " + words : "");
                    }
                    integerPart /= 1000;
                    scaleIndex++;
                }
            }

            if (fractionalPart > 0)
            {
                words += " and " + ((int)(fractionalPart * 100)) + " Paise";
            }

            return words.Trim();
        }

        private string ConvertGroupToWords(int number, string[] ones, string[] tens)
        {
            string result = "";

            int hundreds = number / 100;
            int remainder = number % 100;
            int tensDigit = remainder / 10;
            int onesDigit = remainder % 10;

            if (hundreds > 0)
                result += ones[hundreds] + " Hundred";

            if (remainder > 0)
            {
                if (result.Length > 0)
                    result += " ";

                if (tensDigit == 1)
                {
                    string[] teens = { "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                    result += teens[onesDigit];
                }
                else
                {
                    result += tens[tensDigit];
                    if (onesDigit > 0)
                        result += " " + ones[onesDigit];
                }
            }

            return result;
        }



        public async Task<object> GetAttendanceLogs(
        GetAttendanceLogsRequest request)
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetAttendanceLogsApp",
                new
                {
                    EmployeeId = request.EmployeeId,
                    FromDate = request.FromDate,
                    ToDate = request.ToDate,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                },
                commandType: CommandType.StoredProcedure
            );

            // Result set 1 - pagination information
            var response =
                await multi.ReadFirstOrDefaultAsync();

            if (response == null)
            {
                return new
                {
                    Status = 0,
                    Message = "Unable to fetch attendance logs.",
                    Data = new List<object>()
                };
            }

            // Result set 2 - attendance logs
            var data =
                (await multi.ReadAsync()).ToList();

            return new
            {
                Status = response.Status,
                Message = response.Message,

                PageNumber = response.PageNumber,
                PageSize = response.PageSize,
                TotalRecords = response.TotalRecords,
                TotalPages = response.TotalPages,

                FromDate = response.FromDate,
                ToDate = response.ToDate,

                Data = data
            };
        }



        public async Task<ApiResponse<dynamic>> DisableEmployee(
        int employeeId,
        int? modifiedBy)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", employeeId);
            parameter.Add("@ModifiedBy", modifiedBy);

            using var multi = await connection.QueryMultipleAsync(
                "SP_DisableEmployeeApp",
                parameter,
                commandType: CommandType.StoredProcedure
            );

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response received from stored procedure.",
                    Data = null
                };
            }

            int status = Convert.ToInt32(response.Status ?? 0);
            string message = Convert.ToString(response.Message) ?? "";

            if (status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = message,
                    Data = null
                };
            }

            var employee = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = status,
                Message = message,
                Data = employee
            };
        }


        public async Task<ApiResponse<dynamic>> EnableEmployee(
        int employeeId,
        int? modifiedBy)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@EmployeeId", employeeId);
            parameter.Add("@ModifiedBy", modifiedBy);

            using var multi = await connection.QueryMultipleAsync(
                "SP_EnableEmployeeApp",
                parameter,
                commandType: CommandType.StoredProcedure
            );

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response received from stored procedure.",
                    Data = null
                };
            }

            int status = Convert.ToInt32(response.Status ?? 0);
            string message = Convert.ToString(response.Message) ?? "";

            if (status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = message,
                    Data = null
                };
            }

            var employee = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = status,
                Message = message,
                Data = employee
            };
        }


        public async Task<object> ApplyWorkFromHome(
    ApplyWorkFromHomeRequest request)
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_ApplyWorkFromHomeApp",
                new
                {
                    EmployeeId = request.EmployeeId,
                    FromDate = request.FromDate.Date,
                    ToDate = request.ToDate.Date,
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
                    Message = "Unable to submit work from home request.",
                    Data = (object?)null
                };
            }

            // If request was already applied / rejected
            if (response.Status == 0)
            {
                return new
                {
                    Status = 0,
                    Message = response.Message,
                    Data = (object?)null
                };
            }

            // Result 2: Created WFH request
            var data = await multi.ReadFirstOrDefaultAsync();

            return new
            {
                Status = 1,
                Message = response.Message,
                Data = data
            };
        }


        public async Task<ApiResponse<dynamic>> InsertUpdateEmployeeDocument(
        EmployeeDocumentInsertUpdateRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@DocumentId",
                request.DocumentId,
                DbType.Int32
            );

            parameters.Add(
                "@EmployeeId",
                request.EmployeeId,
                DbType.Int32
            );

            parameters.Add(
                "@DocumentType",
                request.DocumentType,
                DbType.String
            );

            parameters.Add(
                "@DocumentNumber",
                string.IsNullOrWhiteSpace(request.DocumentNumber)
                    ? null
                    : request.DocumentNumber,
                DbType.String
            );

            parameters.Add(
                "@FileName",
                string.IsNullOrWhiteSpace(request.FileName)
                    ? null
                    : request.FileName,
                DbType.String
            );

            parameters.Add(
                "@FilePath",
                string.IsNullOrWhiteSpace(request.FilePath)
                    ? null
                    : request.FilePath,
                DbType.String
            );

            parameters.Add(
                "@ExpiryDate",
                request.ExpiryDate,
                DbType.DateTime
            );

            parameters.Add(
                "@Remarks",
                string.IsNullOrWhiteSpace(request.Remarks)
                    ? null
                    : request.Remarks,
                DbType.String
            );

            parameters.Add(
                "@IsVerified",
                request.IsVerified,
                DbType.Boolean
            );

            parameters.Add(
                "@IsActive",
                request.IsActive,
                DbType.Boolean
            );

            parameters.Add(
                "@UserId",
                request.UserId,
                DbType.Int32
            );

            parameters.Add(
                "@IsEmployeeUpdateAllowed",
                request.IsEmployeeUpdateAllowed,
                DbType.Boolean
            );


            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.SP_UpsertEmployeeDocument",
                parameters,
                commandType: CommandType.StoredProcedure
            );


            if (result == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response returned from stored procedure.",
                    Data = null
                };
            }


            int status = Convert.ToInt32(result.Status);

            string message =
                Convert.ToString(result.Message);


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

                Data = new
                {
                    DocumentId =
                        result.DocumentId == null
                            ? (int?)null
                            : Convert.ToInt32(result.DocumentId),

                    Action =
                        Convert.ToString(result.Action)
                }
            };
        }


        public async Task<ApiResponse<dynamic>> UpdateEmployeePersonalDetails(
        EmployeePersonalDetailsUpdateRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@EmployeeId",
                request.EmployeeId,
                DbType.Int32
            );

            parameters.Add(
                "@FirstName",
                request.FirstName,
                DbType.String
            );

            parameters.Add(
                "@MiddleName",
                request.MiddleName,
                DbType.String
            );

            parameters.Add(
                "@LastName",
                request.LastName,
                DbType.String
            );

            parameters.Add(
                "@Gender",
                request.Gender,
                DbType.String
            );

            parameters.Add(
                "@DOB",
                request.DOB,
                DbType.Date
            );

            parameters.Add(
                "@MaritalStatus",
                request.MaritalStatus,
                DbType.String
            );

            parameters.Add(
                "@BloodGroup",
                request.BloodGroup,
                DbType.String
            );

            parameters.Add(
                "@Email",
                request.Email,
                DbType.String
            );

            parameters.Add(
                "@PersonalEmail",
                request.PersonalEmail,
                DbType.String
            );

            parameters.Add(
                "@MobileNo",
                request.MobileNo,
                DbType.String
            );

            parameters.Add(
                "@AlternateMobileNo",
                request.AlternateMobileNo,
                DbType.String
            );

            parameters.Add(
                "@JoiningDate",
                request.JoiningDate,
                DbType.Date
            );

            parameters.Add(
                "@ConfirmationDate",
                request.ConfirmationDate,
                DbType.Date
            );

            parameters.Add(
                "@AadhaarNo",
                request.AadhaarNo,
                DbType.String
            );

            parameters.Add(
                "@PANNo",
                request.PANNo,
                DbType.String
            );

            parameters.Add(
                "@UANNo",
                request.UANNo,
                DbType.String
            );

            parameters.Add(
                "@ESICNo",
                request.ESICNo,
                DbType.String
            );

            parameters.Add(
                "@ModifiedBy",
                request.ModifiedBy,
                DbType.Int32
            );


            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_UpdateEmployeePersonalDetails",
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

        public async Task<ApiResponse<dynamic>> UpdateClientSideEmployeeAllowedToDateAsync(
    UpdateClientSideEmployeeAllowedToDateRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@PermissionId", request.PermissionId, DbType.Int32);
            parameters.Add("@ToDate", request.ToDate, DbType.Date);
            parameters.Add("@ModifiedBy", request.ModifiedBy, DbType.Int32);

            var response = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.SP_UpdateClientSideEmployeeAllowedToDate",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response returned from stored procedure.",
                    Data = null
                };
            }

            return new ApiResponse<dynamic>
            {
                Status = Convert.ToInt32(response.Status),
                Message = Convert.ToString(response.Message),
                Data = null
            };
        }




        public async Task<ApiResponse<dynamic>> GetEmployeeAllocatedLeaveTypesAsync(
        GetEmployeeAllocatedLeaveTypesRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@EmployeeId",
                request.EmployeeId,
                DbType.Int32
            );

            parameters.Add(
                "@Year",
                request.Year,
                DbType.Int32
            );

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_GetEmployeeAllocatedLeaveTypes",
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

            // Result 2: Allocated Leave Types
            var leaveTypes =
                (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = Convert.ToString(response.Message),
                Data = leaveTypes
            };
        }



        public async Task<ApiResponse<dynamic>> GetEmployeeWorkAnniversariesAsync(
        GetEmployeeWorkAnniversariesRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@Month",
                request.Month,
                DbType.Int32
            );

            parameters.Add(
                "@Day",
                request.Day,
                DbType.Int32
            );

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
                "dbo.SP_GetEmployeeWorkAnniversaries",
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

            // Result 2: Employee anniversaries
            var anniversaries =
                (await multi.ReadAsync<dynamic>()).ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = Convert.ToString(response.Message),
                Data = anniversaries
            };
        }


        public async Task<ApiResponse<dynamic>> UpdateEmployeeAsync(
    UpdateEmployeeRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId);

            parameters.Add("@DepartmentId", request.DepartmentId);
            parameters.Add("@DesignationId", request.DesignationId);
            parameters.Add("@ShiftId", request.ShiftId);
            parameters.Add("@ReportingManagerId", request.ReportingManagerId);

            parameters.Add("@FirstName", request.FirstName);
            parameters.Add("@MiddleName", request.MiddleName);
            parameters.Add("@LastName", request.LastName);

            parameters.Add("@Gender", request.Gender);
            parameters.Add("@DOB", request.DOB);
            parameters.Add("@MaritalStatus", request.MaritalStatus);
            parameters.Add("@BloodGroup", request.BloodGroup);

            parameters.Add("@Email", request.Email);
            parameters.Add("@PersonalEmail", request.PersonalEmail);

            parameters.Add("@MobileNo", request.MobileNo);
            parameters.Add("@AlternateMobileNo", request.AlternateMobileNo);

            parameters.Add("@JoiningDate", request.JoiningDate);
            parameters.Add("@ConfirmationDate", request.ConfirmationDate);

            parameters.Add("@EmployeeType", request.EmployeeType);
            parameters.Add("@EmploymentStatus", request.EmploymentStatus);

            parameters.Add("@ProfilePhoto", request.ProfilePhoto);
            parameters.Add("@Signature", request.Signature);

            parameters.Add("@AadhaarNo", request.AadhaarNo);
            parameters.Add("@PANNo", request.PANNo);
            parameters.Add("@UANNo", request.UANNo);
            parameters.Add("@PFNo", request.PFNo);
            parameters.Add("@ESICNo", request.ESICNo);

            parameters.Add("@IsActive", request.IsActive);

            parameters.Add("@ModifiedBy", request.ModifiedBy);

            parameters.Add("@ModifyAllowed", request.ModifyAllowed);


            using var multi = await connection.QueryMultipleAsync(
                "SP_UpdateEmployee",
                parameters,
                commandType: CommandType.StoredProcedure
            );


            //---------------------------------------------------------
            // RESULT SET 1
            //---------------------------------------------------------
            var response =
                await multi.ReadFirstOrDefaultAsync<dynamic>();


            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response received from stored procedure.",
                    Data = null
                };
            }


            int status = Convert.ToInt32(response.Status);

            string message =
                Convert.ToString(response.Message) ?? "";

            if (status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = message,
                    Data = null
                };
            }
            var employee =
                await multi.ReadFirstOrDefaultAsync<dynamic>();
            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = message,
                Data = employee
            };
        }


        public async Task<ApiResponse<dynamic>> InsertEmployeeResignationAsync(
        InsertEmployeeResignationRequest request)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@ResignationDate", request.ResignationDate);
            parameters.Add(
                "@RequestedLastWorkingDate",
                request.RequestedLastWorkingDate
            );
            parameters.Add("@Reason", request.Reason);
            parameters.Add("@EmployeeRemarks", request.EmployeeRemarks);
            parameters.Add("@CreatedBy", request.CreatedBy);

            using var multi = await connection.QueryMultipleAsync(
                "SP_InsertEmployeeResignation",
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
                    Message = "No response received from stored procedure.",
                    Data = null
                };
            }

            int status = Convert.ToInt32(response.Status);

            string message =
                Convert.ToString(response.Message) ?? "";

            if (status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = message,
                    Data = null
                };
            }
            var resignation =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = message,
                Data = resignation
            };
        }

        public async Task<ApiResponse<dynamic>> GetEmployeeResignationsAsync(
        GetEmployeeResignationsRequest request)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@Status", request.Status);
            parameters.Add("@FromDate", request.FromDate);
            parameters.Add("@ToDate", request.ToDate);

            var data = await connection.QueryAsync<dynamic>(
                "dbo.SP_GetAllEmployeeResignations",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = "Resignation list fetched successfully.",
                Data = data
            };
        }



        public async Task<ApiResponse<dynamic>> GetEmployeeGenderAndTypeSummaryAsync(
        GetEmployeeGenderAndTypeSummaryRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_GetEmployeeGenderAndTypeSummary",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // First result
            var firstResult =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (firstResult == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response received from stored procedure.",
                    Data = null
                };
            }

            // Check if SP returned an error response
            if (firstResult is IDictionary<string, object> dictionary &&
                dictionary.ContainsKey("Status"))
            {
                var status = Convert.ToInt32(dictionary["Status"]);

                if (status == 0)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = Convert.ToString(dictionary["Message"]) ?? "",
                        Data = null
                    };
                }
            }

            // First result = Gender summary
            var genderSummary = firstResult;

            // Second result = Employment Type summary
            var employmentTypeSummary =
                await multi.ReadAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = "Employee gender and employment type summary fetched successfully.",
                Data = new
                {
                    genderSummary = genderSummary,
                    employmentTypeSummary = employmentTypeSummary
                }
            };
        }


        public async Task<ApiResponse<dynamic>> ApproveEmployeeResignationAsync(
        ApproveEmployeeResignationRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@ResignationId", request.ResignationId);
            parameters.Add("@ApprovedLastWorkingDate", request.ApprovedLastWorkingDate);
            parameters.Add("@IsNoticePeriod", request.IsNoticePeriod);
            parameters.Add("@NoticePeriodDays", request.NoticePeriodDays);
            parameters.Add("@ApprovedBy", request.ApprovedBy);
            parameters.Add("@ApprovalRemarks", request.ApprovalRemarks);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_ApproveEmployeeResignation",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // First result = status/message
            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response received from stored procedure.",
                    Data = null
                };
            }

            int status = Convert.ToInt32(response.Status);
            string message = Convert.ToString(response.Message) ?? "";

            if (status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = message,
                    Data = null
                };
            }

            // Second result = updated resignation
            var resignation = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = message,
                Data = resignation
            };
        }


        public async Task<ApiResponse<dynamic>> GetEmployeeStatusSummaryAsync(
        GetEmployeeStatusSummaryRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@FromDate", request.FromDate);
            parameters.Add("@ToDate", request.ToDate);

            var data = await connection.QueryAsync<dynamic>(
                "dbo.SP_GetEmployeeStatusSummary",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var result = data.FirstOrDefault();

            if (result == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response received from stored procedure.",
                    Data = null
                };
            }

            // Error returned from SP
            if (result.Status != null &&
                Convert.ToInt32(result.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = Convert.ToString(result.Message) ?? "Something went wrong.",
                    Data = null
                };
            }

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = "Employee status summary fetched successfully.",
                Data = result
            };
        }


        public async Task<ApiResponse<dynamic>> GenerateMonthlyPayrollAsync(
        GenerateMonthlyPayrollRequest request)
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

                parameters.Add(
                    "@SalaryMonth",
                    request.SalaryMonth,
                    DbType.Int32
                );

                parameters.Add(
                    "@SalaryYear",
                    request.SalaryYear,
                    DbType.Int32
                );

                parameters.Add(
                    "@EmployeeId",
                    request.EmployeeId,
                    DbType.Int32
                );

                parameters.Add(
                    "@CreatedBy",
                    request.CreatedBy,
                    DbType.Int32
                );
                using var multi =
                    await connection.QueryMultipleAsync(
                        "dbo.SP_GenerateAndGetMonthlyPayroll",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );
                var response = await multi.ReadFirstOrDefaultAsync<dynamic>();
                if (response == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from payroll procedure.",
                        Data = null
                    };
                }


                if ((int)response.Status != 1)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = response.Message?.ToString()
                                  ?? "Payroll generation failed.",
                        Data = null
                    };
                }
                var data =
                    await multi.ReadAsync<dynamic>();
                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = response.Message?.ToString() ?? "Monthly payroll generated successfully.",
                    Data = data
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


        public async Task<dynamic> CheckClientSideEmployeeAllowedAsync(int employeeId)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", employeeId, DbType.Int32);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SP_CheckClientSideEmployeeAllowed",
                    parameters,
            commandType: CommandType.StoredProcedure
        );

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> AddEmployeeOvertimeAllowedAsync(
    AddEmployeeOvertimeAllowedRequest request)
        {
            try
            {
                var parameters = new DynamicParameters();

                using var connection = _context.CreateConnection();

                parameters.Add(
                    "@EmployeeId",
                    request.EmployeeId,
                    DbType.Int32
                );

                parameters.Add(
                    "@PermissionDate",
                    request.PermissionDate.Date,
                    DbType.Date
                );

                parameters.Add(
                    "@PermissionType",
                    request.PermissionType,
                    DbType.String
                );

                parameters.Add(
                    "@HolidayId",
                    request.HolidayId,
                    DbType.Int32
                );

                parameters.Add(
                    "@Reason",
                    request.Reason,
                    DbType.String
                );

                parameters.Add(
                    "@CreatedBy",
                    request.CreatedBy,
                    DbType.Int32
                );

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SP_AddEmployeeOvertimeAllowed",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> CheckEmployeeAttendanceAllowedAsync(
            int? employeeId,
            DateTime? fromDate,
            DateTime? toDate)
        {
            try
            {
                var parameters = new DynamicParameters();

                parameters.Add(
                    "@EmployeeId",
                    employeeId,
                    DbType.Int32
                );

                parameters.Add(
                    "@FromDate",
                    fromDate?.Date,
                    DbType.Date
                );

                parameters.Add(
                    "@ToDate",
                    toDate?.Date,
                    DbType.Date
                );

                using var connection = _context.CreateConnection();

                var result = await connection.QueryAsync<dynamic>(
                    "SP_CheckEmployeeAttendanceAllowed",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }



        public async Task<dynamic> AddAppVersionAsync(AppVersionRequest request)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@Platform", request.Platform, DbType.String);
            parameters.Add("@VersionCode", request.VersionCode, DbType.Int32);
            parameters.Add("@VersionName", request.VersionName, DbType.String);
            parameters.Add("@DownloadUrl", request.DownloadUrl, DbType.String);
            parameters.Add("@ReleaseNotes", request.ReleaseNotes, DbType.String);
            parameters.Add("@IsMandatory", request.IsMandatory, DbType.Boolean);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);

            using var connection = _context.CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_AddAppVersion",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }



        public async Task<dynamic> GetLatestAppVersionAsync(string platform)
        {
            var parameters = new DynamicParameters();

            parameters.Add(
                "@Platform",
                platform,
                DbType.String
            );

            using var connection = _context.CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_GetLatestAppVersion",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<ApiResponse<dynamic>> GetEmployee60Async(
                GetEmployee60Request request)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", request.EmployeeId);
                parameters.Add("@Month", request.Month);
                parameters.Add("@Year", request.Year);

                using var multi = await connection.QueryMultipleAsync(
                    "dbo.SP_GetEmployee60",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                var employeeDetails = (await multi.ReadAsync<dynamic>())
                    .ToList();
                var attendanceSummary = (await multi.ReadAsync<dynamic>())
                    .ToList();
                var dailyAttendance = (await multi.ReadAsync<dynamic>())
                    .ToList();
                var wfhDetails = (await multi.ReadAsync<dynamic>())
                    .ToList();
                var leaveDetails = (await multi.ReadAsync<dynamic>())
                    .ToList();
                var holidays = (await multi.ReadAsync<dynamic>())
                    .ToList();
                var salaryStructure = (await multi.ReadAsync<dynamic>())
                    .ToList();
                var monthlySalary = (await multi.ReadAsync<dynamic>())
                    .ToList();
                var yearlyAttendance = (await multi.ReadAsync<dynamic>())
                    .ToList();
                var finalResponse = (await multi.ReadAsync<dynamic>())
                    .FirstOrDefault();
                if (finalResponse == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from stored procedure."
                    };
                }
                if (Convert.ToInt32(finalResponse.Status) == 0)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = finalResponse.Message?.ToString()
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = finalResponse.Message?.ToString()
                        ?? "Employee dashboard loaded successfully.",

                    Data = new
                    {
                        EmployeeDetails = employeeDetails.FirstOrDefault(),
                        AttendanceSummary = attendanceSummary.FirstOrDefault(),
                        DailyAttendance = dailyAttendance,
                        WFHDetails = wfhDetails,
                        LeaveDetails = leaveDetails,
                        Holidays = holidays,
                        SalaryStructure = salaryStructure.FirstOrDefault(),
                        MonthlySalary = monthlySalary.FirstOrDefault(),
                        YearlyAttendance = yearlyAttendance.FirstOrDefault()
                    }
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




        public async Task<EmployeeAdvanceEligibilityModel?>
            GetEmployeeAdvanceEligibilityAsync(int employeeId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EmployeeId", employeeId, DbType.Int32);

            var result = await connection.QuerySingleOrDefaultAsync
                <EmployeeAdvanceEligibilityModel>(
                    "dbo.SP_GetEmployeeAdvanceEligibility",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

            return result;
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


        public async Task<dynamic?> SaveEmployeeVaccineMasterAsync(
            SaveEmployeeVaccineMasterRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@VaccineId", request.VaccineId, DbType.Int32);
            parameters.Add("@VaccineName", request.VaccineName, DbType.String);
            parameters.Add("@Description", request.Description, DbType.String);
            parameters.Add("@IsActive", request.IsActive, DbType.Boolean);
            parameters.Add("@CreatedBy", request.CreatedBy, DbType.Int32);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.SP_SaveEmployeeVaccineMasterApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        public async Task<IEnumerable<dynamic>> GetEmployeeVaccineMasterAsync(
            int? vaccineId,
            bool? isActive)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@VaccineId", vaccineId, DbType.Int32);
            parameters.Add("@IsActive", isActive, DbType.Boolean);

            var result = await connection.QueryAsync(
                "dbo.SP_GetEmployeeVaccineMasterApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<dynamic?> SaveEmployeeVaccinationAsync(
            SaveEmployeeVaccinationRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", request.EmployeeId, DbType.Int32);
            parameters.Add("@VaccineId", request.VaccineId, DbType.Int32);
            parameters.Add("@IsVaccinated", request.IsVaccinated, DbType.Boolean);
            parameters.Add(
                "@VaccinatedDateTime",
                request.VaccinatedDateTime,
                DbType.DateTime2);
            parameters.Add("@CreatedBy", request.CreatedBy, DbType.Int32);
            parameters.Add("@ModifiedBy", request.ModifiedBy, DbType.Int32);

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.SP_SaveEmployeeVaccinationApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }



        public async Task<dynamic?> UpdateEmployeeAllowSelfie(
            UpdateEmployeeAllowSelfieRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add(
                "@EmployeeIds",
                request.EmployeeIds,
                DbType.String
            );

            parameters.Add(
                "@AllowSelfie",
                request.AllowSelfie,
                DbType.Boolean
            );

            parameters.Add(
                "@AllowVideo",
                request.AllowVideo,
                DbType.Boolean
            );

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.SP_UpdateEmployeeAllowSelfie",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }




        public async Task<dynamic?> GetEmployeeAllowSelfie(int employeeId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EmployeeId", employeeId);

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.SP_GetEmployeeAllowSelfie",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }




        public async Task<ApiResponse<dynamic>> SaveEmployeeExperienceAsync(
            SaveEmployeeExperienceRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@ExperienceId", request.ExperienceId, DbType.Int32);
                parameters.Add("@EmployeeId", request.EmployeeId, DbType.Int32);
                parameters.Add("@CompanyName", request.CompanyName, DbType.String);
                parameters.Add("@Designation", request.Designation, DbType.String);
                parameters.Add("@FromDate", request.FromDate, DbType.Date);
                parameters.Add("@ToDate", request.ToDate, DbType.Date);
                parameters.Add("@TotalExperience", request.TotalExperience, DbType.String);
                parameters.Add("@LastSalary", request.LastSalary, DbType.Decimal);
                parameters.Add("@ReasonForLeaving", request.ReasonForLeaving, DbType.String);
                parameters.Add("@ExperienceCertificate", request.ExperienceCertificate, DbType.String);
                parameters.Add("@CreatedBy", request.CreatedBy, DbType.Int32);
                parameters.Add("@ModifiedBy", request.ModifiedBy, DbType.Int32);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_SaveEmployeeExperience",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 60
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from stored procedure.",
                        Data = null
                    };
                }

                var response = (IDictionary<string, object>)result;

                int status = Convert.ToInt32(response["Status"]);

                string message = response.TryGetValue("Message", out var messageValue)
                    ? Convert.ToString(messageValue) ?? "Operation completed."
                    : "Operation completed.";

                return new ApiResponse<dynamic>
                {
                    Status = status,
                    Message = message,
                    Data = status == 1 ? result : null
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



        public async Task<ApiResponse<dynamic>> GetEmployeeExperienceAsync(
    GetEmployeeExperienceRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@CompanyId", request.CompanyId, DbType.Int32);
                parameters.Add("@BranchIds", request.BranchIds, DbType.String);
                parameters.Add("@DepartmentIds", request.DepartmentIds, DbType.String);
                parameters.Add("@EmployeeId", request.EmployeeId, DbType.Int32);

                var data = (await connection.QueryAsync<dynamic>(
                    "dbo.SP_GetEmployeeExperience",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 60
                )).ToList();

                // Handle validation or SQL error response.
                if (data.Count == 1 &&
                    data[0] is IDictionary<string, object> row &&
                    row.ContainsKey("Status") &&
                    row.ContainsKey("Message") &&
                    !row.ContainsKey("ExperienceId"))
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = Convert.ToString(row["Message"])
                                  ?? "Failed to fetch employee experience.",
                        Data = null
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = data.Count > 0
                        ? "Employee experience fetched successfully."
                        : "No employee experience records found.",
                    Data = data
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



        public async Task<ApiResponse<dynamic>> DeleteEmployeeExperienceAsync(
            DeleteEmployeeExperienceRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@ExperienceId", request.ExperienceId, DbType.Int32);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_DeleteEmployeeExperience",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 60
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from stored procedure.",
                        Data = null
                    };
                }

                var response = (IDictionary<string, object>)result;

                int status = Convert.ToInt32(response["Status"]);

                string message = Convert.ToString(response["Message"])
                                 ?? "Operation completed.";

                return new ApiResponse<dynamic>
                {
                    Status = status,
                    Message = message,
                    Data = null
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



        public async Task<ApiResponse<dynamic>> UpdateEmployeeDocumentVerificationAsync(
            UpdateEmployeeDocumentVerificationRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@DocumentId", request.DocumentId, DbType.Int32);
                parameters.Add("@IsVerified", request.IsVerified, DbType.Boolean);
                parameters.Add("@ModifiedBy", request.ModifiedBy, DbType.Int32);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_UpdateEmployeeDocumentVerification",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 60
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from stored procedure.",
                        Data = null
                    };
                }

                var response = (IDictionary<string, object>)result;

                int status = Convert.ToInt32(response["Status"]);

                string message = Convert.ToString(response["Message"])
                                 ?? "Operation completed.";

                return new ApiResponse<dynamic>
                {
                    Status = status,
                    Message = message,
                    Data = null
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


        public async Task<ApiResponse<dynamic>> GetEmployeeAllLeaveTypes(
    GetEmployeeAllLeaveTypesRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@EmployeeId", request.EmployeeId, DbType.Int32);
                parameters.Add("@Year", request.Year, DbType.Int32);

                using var multi = await connection.QueryMultipleAsync(
                    "SP_GetEmployeeAllLeaveTypes",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                var status = await multi.ReadFirstOrDefaultAsync<dynamic>();

                if (status == null || Convert.ToInt32(status.Status) == 0)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = status?.Message ?? "Employee leave types not found.",
                        Data = null
                    };
                }

                var leaveTypes = (await multi.ReadAsync<dynamic>()).ToList();

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = status.Message,
                    Data = leaveTypes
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

