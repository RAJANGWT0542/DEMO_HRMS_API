using Dapper;
using System.Data;
using HRManagement.API.Models.Request;
using HRManagement.API.Models.Common;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;

namespace HRManagement.API.Repository
{
    public class AssetsRepository : IAssetsRepository
    {
        private readonly DapperContext _context;

        public AssetsRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<dynamic>> CreateAssetCategory(
            AssetCategoryRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@Action", "CREATE");
                parameters.Add("@CategoryName", request.CategoryName);
                parameters.Add("@Description", request.Description);
                parameters.Add("@CreatedBy", request.CreatedBy);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_ManageAssetCategory",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return new ApiResponse<dynamic>
                {
                    Status = result?.Status ?? 0,
                    Message = result?.Message ?? "Unable to create asset category.",
                    Data = result,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null,
                    Token = null
                };
            }
        }

        public async Task<ApiResponse<dynamic>> UpdateAssetCategory(
            AssetCategoryRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@Action", "UPDATE");
                parameters.Add("@CategoryId", request.CategoryId);
                parameters.Add("@CategoryName", request.CategoryName);
                parameters.Add("@Description", request.Description);
                parameters.Add("@ModifiedBy", request.ModifiedBy);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_ManageAssetCategory",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return new ApiResponse<dynamic>
                {
                    Status = result?.Status ?? 0,
                    Message = result?.Message ?? "Unable to update asset category.",
                    Data = result,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null,
                    Token = null
                };
            }
        }

        public async Task<ApiResponse<dynamic>> GetAssetCategories()
        {
            try
            {
                using var connection = _context.CreateConnection();

                var result = await connection.QueryAsync<dynamic>(
                    "dbo.SP_ManageAssetCategory",
                    new { Action = "GET" },
                    commandType: CommandType.StoredProcedure
                );

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Active asset categories fetched successfully.",
                    Data = result,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null,
                    Token = null
                };
            }
        }


        public async Task<ApiResponse<dynamic>> UpdateAssetCategoryStatus(
            UpdateAssetCategoryStatusRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@CategoryId", request.CategoryId);
                parameters.Add("@IsActive", request.IsActive);
                parameters.Add("@ModifiedBy", request.ModifiedBy);
                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_UpdateAssetCategoryStatus",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return new ApiResponse<dynamic>
                {
                    Status = result?.Status ?? 0,
                    Message = result?.Message ?? "Unable to update asset category status.",
                    Data = result,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null,
                    Token = null
                };
            }
        }



        public async Task<ApiResponse<dynamic>> CreateAsset(
            AssetRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = BuildParameters(request, "CREATE");

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_ManageAssets",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return new ApiResponse<dynamic>
                {
                    Status = result?.Status ?? 0,
                    Message = result?.Message ?? "Unable to create asset.",
                    Data = result,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return ErrorResponse(ex);
            }
        }

        public async Task<ApiResponse<dynamic>> UpdateAsset(
            AssetRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = BuildParameters(request, "UPDATE");

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_ManageAssets",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return new ApiResponse<dynamic>
                {
                    Status = result?.Status ?? 0,
                    Message = result?.Message ?? "Unable to update asset.",
                    Data = result,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return ErrorResponse(ex);
            }
        }



        public async Task<ApiResponse<dynamic>> GetAssets(AssetRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@Action", "GET");
                parameters.Add("@AssetId", request.AssetId);
                parameters.Add("@CategoryId", request.CategoryId);
                parameters.Add("@BranchId", request.BranchId);
                parameters.Add("@FromDate", request.FromDate?.Date);
                parameters.Add("@ToDate", request.ToDate?.Date);
                parameters.Add("@IsActive", request.IsActive);

                var result = (await connection.QueryAsync<dynamic>(
                    "dbo.SP_ManageAssets",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).ToList();

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Assets fetched successfully.",
                    Data = result,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return ErrorResponse(ex);
            }
        }

        public async Task<ApiResponse<dynamic>> UpdateAssetStatus(
            AssetStatusRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@Action", "STATUS");
                parameters.Add("@AssetId", request.AssetId);
                parameters.Add("@IsActive", request.IsActive);
                parameters.Add("@ModifiedBy", request.ModifiedBy);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_ManageAssets",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return new ApiResponse<dynamic>
                {
                    Status = result?.Status ?? 0,
                    Message = result?.Message ?? "Unable to update asset status.",
                    Data = result,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return ErrorResponse(ex);
            }
        }

        private static DynamicParameters BuildParameters(
            AssetRequest request,
            string action)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Action", action);
            parameters.Add("@AssetId", request.AssetId);
            parameters.Add("@AssetName", request.AssetName);
            parameters.Add("@CategoryId", request.CategoryId);
            parameters.Add("@Brand", request.Brand);
            parameters.Add("@Model", request.Model);
            parameters.Add("@SerialNumber", request.SerialNumber);
            parameters.Add("@PurchaseDate", request.PurchaseDate);
            parameters.Add("@PurchaseCost", request.PurchaseCost);
            parameters.Add("@WarrantyExpiryDate", request.WarrantyExpiryDate);
            parameters.Add("@VendorName", request.VendorName);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@Location", request.Location);
            parameters.Add("@AssetStatus", request.AssetStatus);
            parameters.Add("@ConditionStatus", request.ConditionStatus);
            parameters.Add("@Description", request.Description);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@CreatedBy", request.CreatedBy);
            parameters.Add("@ModifiedBy", request.ModifiedBy);
            parameters.Add("@Qty", request.Qty);

            return parameters;
        }

        private static ApiResponse<dynamic> ErrorResponse(Exception ex)
        {
            return new ApiResponse<dynamic>
            {
                Status = 0,
                Message = ex.Message,
                Data = null,
                Token = null
            };
        }



        public async Task<ApiResponse<dynamic>> ManageAssetAllocation(
            AssetAllocationRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@Action", request.Action.ToUpperInvariant());
                parameters.Add("@AllocationId", request.AllocationId);
                parameters.Add("@AssetId", request.AssetId);
                parameters.Add("@EmployeeId", request.EmployeeId);
                parameters.Add("@AllocationDate", request.AllocationDate?.Date);
                parameters.Add("@ExpectedReturnDate", request.ExpectedReturnDate?.Date);
                parameters.Add("@ActualReturnDate", request.ActualReturnDate?.Date);
                parameters.Add("@AllocationStatus", request.AllocationStatus);
                parameters.Add("@Remarks", request.Remarks);
                parameters.Add("@AllocatedBy", request.AllocatedBy);
                parameters.Add("@FromDate", request.FromDate?.Date);
                parameters.Add("@ToDate", request.ToDate?.Date);
                parameters.Add("@Qty", request.Qty ?? 1);

                var rows = (await connection.QueryAsync<dynamic>(
                    "dbo.SP_ManageAssetAllocation",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).ToList();

                var result = rows.FirstOrDefault();

                // Handle stored procedure validation errors.
                if (result != null)
                {
                    var values = (IDictionary<string, object>)result;

                    if (values.TryGetValue("Status", out var statusValue)
                        && Convert.ToInt32(statusValue) == 0)
                    {
                        return new ApiResponse<dynamic>
                        {
                            Status = 0,
                            Message = values.TryGetValue("Message", out var message)
                                ? message?.ToString() ?? "Operation failed."
                                : "Operation failed.",
                            Data = result,
                            Token = null
                        };
                    }
                }

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = request.Action.Equals(
                        "GET", StringComparison.OrdinalIgnoreCase)
                            ? "Asset allocations fetched successfully."
                            : result?.Message ?? "Operation completed successfully.",
                    Data = request.Action.Equals(
                        "GET", StringComparison.OrdinalIgnoreCase)
                            ? rows
                            : result,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null,
                    Token = null
                };
            }
        }


        public async Task<ApiResponse<dynamic>> GetAssetDashboardSummary(
            AssetDashboardSummaryRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.BranchIds))
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "BranchIds are required.",
                        Data = null
                    };
                }

                var branchIds = request.BranchIds
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => int.TryParse(x.Trim(), out var id) ? id : 0)
                    .ToList();

                if (branchIds.Count == 0 || branchIds.Any(id => id <= 0))
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "BranchIds must contain valid positive integers.",
                        Data = null
                    };
                }

                if (request.FromDate.HasValue &&
                    request.ToDate.HasValue &&
                    request.FromDate.Value.Date > request.ToDate.Value.Date)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "FromDate cannot be greater than ToDate.",
                        Data = null
                    };
                }

                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add(
                    "@BranchIds",
                    string.Join(",", branchIds.Distinct()),
                    DbType.String
                );

                parameters.Add("@FromDate", request.FromDate?.Date, DbType.Date);
                parameters.Add("@ToDate", request.ToDate?.Date, DbType.Date);

                var result = await connection.QueryAsync(
                    "dbo.SP_GetAssetDashboardSummary",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Asset dashboard summary fetched successfully.",
                    Data = result.ToList()
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = $"Failed to fetch asset dashboard summary: {ex.Message}",
                    Data = null
                };
            }
        }


        public async Task<ApiResponse<dynamic>> GetAssetAllocationsByEmployeeIds(
        GetAssetAllocationsByEmployeeIdsRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add(
                    "@EmployeeIds",
                    request.EmployeeIds,
                    DbType.String);

                var data = (await connection.QueryAsync<dynamic>(
                    "dbo.SP_GetAssetAllocationsByEmployeeIds",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 60
                )).ToList();

                // Handle validation or SQL error returned by stored procedure.
                if (data.Count == 1 &&
                    data[0] is IDictionary<string, object> row &&
                    row.ContainsKey("Status") &&
                    row.ContainsKey("Message") &&
                    !row.ContainsKey("AllocationId"))
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = Convert.ToString(row["Message"])
                                  ?? "Failed to fetch asset allocations.",
                        Data = null
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = data.Count > 0
                        ? "Employee asset allocations fetched successfully."
                        : "No asset allocations found for the selected employees.",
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


    }
}