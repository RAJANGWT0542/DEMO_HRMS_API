using Dapper;
using System.Data;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using YourProject.Models;
using HRManagement.API.Models.Common;
using HRManagement.API.Models;

namespace HRManagement.API.Repositories
{
    public class SignaturesMasterRepository : ISignaturesMasterRepository
    {
        private readonly DapperContext _context;

        public SignaturesMasterRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<dynamic>> SaveSignatureAsync(
        SignaturesMasterModel model)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@SignatureType", model.SignatureType);
                parameters.Add("@PersonName", model.PersonName);
                parameters.Add("@Designation", model.Designation);
                parameters.Add("@DepartmentName", model.DepartmentName);
                parameters.Add("@EmployeeId", model.EmployeeId);
                parameters.Add("@CompanyId", model.CompanyId);
                parameters.Add("@BranchId", model.BranchId);
                parameters.Add("@OrganizationName", model.OrganizationName);
                parameters.Add("@SignatureBase64", model.SignatureBase64);
                parameters.Add("@SignatureMimeType", model.SignatureMimeType);
                parameters.Add("@CreatedBy", model.CreatedBy);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_InsertSignaturesMaster",
                    parameters,
                    commandType: CommandType.StoredProcedure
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

                return new ApiResponse<dynamic>
                {
                    Status = (int)result.Status,
                    Message = (string)result.Message,
                    Data = result.SignatureId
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


        public async Task<ApiResponse<dynamic>> GetSignaturesAsync(
            GetSignaturesMasterRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                string? signatureTypes = request.SignatureTypes == null
                    || request.SignatureTypes.Count == 0
                    ? null
                    : string.Join(",", request.SignatureTypes);

                parameters.Add(
                    "@SignatureTypes",
                    signatureTypes,
                    DbType.String);

                parameters.Add("@CompanyId", request.CompanyId);
                parameters.Add("@BranchId", request.BranchId);
                parameters.Add("@IsActive", request.IsActive);

                var result = await connection.QueryAsync(
                    "dbo.SP_GetSignaturesMaster",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = result.Any()
                        ? "Signatures fetched successfully."
                        : "No signatures found.",
                    Data = result.ToList()
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = $"Failed to fetch signatures: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}