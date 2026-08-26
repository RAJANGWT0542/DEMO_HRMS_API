using System.Data;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Company;

namespace HRManagement.API.Repository
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly DapperContext _context;

        public CompanyRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<dynamic>> AddCompany(AddCompanyRequest request)
        {
            using var connection = _context.CreateConnection();
            var parameter = new DynamicParameters();
            parameter.Add("@CompanyCode", request.CompanyCode);
            parameter.Add("@CompanyName", request.CompanyName);
            parameter.Add("@CompanyShortName", request.CompanyShortName);
            parameter.Add("@RegistrationNo", request.RegistrationNo);
            parameter.Add("@GSTNo", request.GSTNo);
            parameter.Add("@PANNo", request.PANNo);
            parameter.Add("@CINNo", request.CINNo);
            parameter.Add("@Email", request.Email);
            parameter.Add("@PhoneNo", request.PhoneNo);
            parameter.Add("@AlternatePhoneNo", request.AlternatePhoneNo);
            parameter.Add("@Website", request.Website);
            parameter.Add("@Logo", request.Logo);
            parameter.Add("@AddressLine1", request.AddressLine1);
            parameter.Add("@AddressLine2", request.AddressLine2);
            parameter.Add("@City", request.City);
            parameter.Add("@State", request.State);
            parameter.Add("@Country", request.Country);
            parameter.Add("@PinCode", request.PinCode);
            parameter.Add("@TimeZone", request.TimeZone);
            parameter.Add("@Currency", request.Currency);
            parameter.Add("@FinancialYearStart", request.FinancialYearStart);
            parameter.Add("@FinancialYearEnd", request.FinancialYearEnd);
            parameter.Add("@IsActive", request.IsActive);
            parameter.Add("@CreatedBy", request.CreatedBy);
            parameter.Add("@CompanyLatitude", request.CompanyLatitude);
            parameter.Add("@CompanyLongitude", request.CompanyLongitude);
            parameter.Add("@AttendanceRadiusMeters", request.AttendanceRadiusMeters);

            using var multi = await connection.QueryMultipleAsync(
                "S_InsertCompany",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Stored procedure did not return any response.",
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

            var company = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = status,
                Message = message,
                Data = company
            };
        }




        public async Task<ApiResponse<dynamic>> AddBranch(AddBranchRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@CompanyId", request.CompanyId);
            parameter.Add("@BranchCode", request.BranchCode);
            parameter.Add("@BranchName", request.BranchName);
            parameter.Add("@BranchShortName", request.BranchShortName);

            parameter.Add("@Email", request.Email);
            parameter.Add("@PhoneNo", request.PhoneNo);
            parameter.Add("@AlternatePhoneNo", request.AlternatePhoneNo);
            parameter.Add("@GSTNo", request.GSTNo);

            parameter.Add("@AddressLine1", request.AddressLine1);
            parameter.Add("@AddressLine2", request.AddressLine2);
            parameter.Add("@City", request.City);
            parameter.Add("@State", request.State);
            parameter.Add("@Country", request.Country);
            parameter.Add("@PinCode", request.PinCode);

            parameter.Add("@ManagerName", request.ManagerName);

            parameter.Add("@IsHeadOffice", request.IsHeadOffice);
            parameter.Add("@IsActive", request.IsActive);
            parameter.Add("@CreatedBy", request.CreatedBy);
            parameter.Add("@BranchType", request.BranchType);

            // New branch location fields
            parameter.Add("@BranchLatitude", request.BranchLatitude);
            parameter.Add("@BranchLongitude", request.BranchLongitude);
            parameter.Add("@BranchAddress", request.BranchAddress);


            using var multi = await connection.QueryMultipleAsync(
                "S_InsertBranch",
                parameter,
                commandType: CommandType.StoredProcedure
            );


            // Result Set 1
            var response =
                await multi.ReadFirstOrDefaultAsync<dynamic>();


            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response received.",
                    Data = null
                };
            }


            int status =
                Convert.ToInt32(response.Status ?? 0);


            if (status == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message =
                        Convert.ToString(response.Message)
                        ?? "Unable to add branch.",

                    Data = null
                };
            }


            // Result Set 2
            var branch =
                await multi.ReadFirstOrDefaultAsync<dynamic>();


            return new ApiResponse<dynamic>
            {
                Status = status,

                Message =
                    Convert.ToString(response.Message)
                    ?? "Branch added successfully.",

                Data = branch
            };
        }



        public async Task<ApiResponse<dynamic>> AddDepartment(AddDepartmentRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@CompanyId", request.CompanyId);
            parameter.Add("@BranchId", request.BranchId);
            parameter.Add("@DepartmentName", request.DepartmentName);
            parameter.Add("@DepartmentShortName", request.DepartmentShortName);
            parameter.Add("@DepartmentHead", request.DepartmentHead);
            parameter.Add("@Description", request.Description);
            parameter.Add("@IsActive", request.IsActive);
            parameter.Add("@CreatedBy", request.CreatedBy);

            using var multi = await connection.QueryMultipleAsync(
                "S_InsertDepartment",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response received.",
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

            var department = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = message,
                Data = department
            };
        }

        public async Task<ApiResponse<dynamic>> AddDesignation(AddDesignationRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@DepartmentId", request.DepartmentId);
            parameter.Add("@DesignationName", request.DesignationName);
            parameter.Add("@DesignationShortName", request.DesignationShortName);
            parameter.Add("@Description", request.Description);
            parameter.Add("@IsActive", request.IsActive);
            parameter.Add("@CreatedBy", request.CreatedBy);


            using var multi = await connection.QueryMultipleAsync(
                "S_InsertDesignation",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response received.",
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

            var designation = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = status,
                Message = message,
                Data = designation
            };
        }


        public async Task<ApiResponse<dynamic>> AddRole(AddRoleRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameter = new DynamicParameters();

                parameter.Add("@RoleName", request.RoleName);
                parameter.Add("@Description", request.Description);
                parameter.Add("@IsActive", request.IsActive);
                parameter.Add("@CreatedBy", request.CreatedBy);

                using var multi = await connection.QueryMultipleAsync(
                    "S_InsertRole",
                    parameter,
                    commandType: CommandType.StoredProcedure);

                var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

                if (response == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received.",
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

                var role = await multi.ReadFirstOrDefaultAsync<dynamic>();

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = Convert.ToString(response.Message),
                    Data = role
                };
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2812)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Stored procedure 'S_InsertRole' is not created.",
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




        public async Task<ApiResponse<dynamic>> AddShift(AddShiftRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameter = new DynamicParameters();

            parameter.Add("@ShiftCode", request.ShiftCode);
            parameter.Add("@ShiftName", request.ShiftName);
            parameter.Add("@StartTime", request.StartTime);
            parameter.Add("@EndTime", request.EndTime);
            parameter.Add("@GraceTimeInMinutes", request.GraceTimeInMinutes);
            parameter.Add("@WorkingHours", request.WorkingHours);
            parameter.Add("@IsNightShift", request.IsNightShift);
            parameter.Add("@IsActive", request.IsActive);
            parameter.Add("@CreatedBy", request.CreatedBy);

            using var multi = await connection.QueryMultipleAsync(
                "S_InsertShift",
                parameter,
                commandType: CommandType.StoredProcedure);

            var response = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "No response received.",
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

            var shift = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = Convert.ToString(response.Message),
                Data = shift
            };
        }



    }
}