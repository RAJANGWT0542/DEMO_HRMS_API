using System.Data;
using System.Text.Json;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Models;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Training;
using HRManagement.API.Repositories.Interfaces;

namespace HRManagement.API.Repositories
{
    public class TrainingContentModuleRepository
        : ITrainingContentModuleRepository
    {
        private readonly DapperContext _context;

        public TrainingContentModuleRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<dynamic>> SaveTrainingContentModuleAsync(
            TrainingContentModuleRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ModuleId", request.ModuleId);
            parameters.Add("@ModuleTopic", request.ModuleTopic);
            parameters.Add("@Description", request.Description);
            parameters.Add("@CreatedBy", request.CreatedBy);
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);

            var result = await connection.QuerySingleAsync<dynamic>(
                "dbo.SP_InsertUpdateTrainingContentModule",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return new ApiResponse<dynamic>
            {
                Status = (bool)result.Status ? 1 : 0,
                Message = (string)result.Message,
                Data = new
                {
                    ModuleId = (int)result.ModuleId
                }
            };
        }



        public async Task<ApiResponse<dynamic>> GetTrainingContentModulesAsync(
            GetTrainingContentModulesRequest request)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@ModuleId", request.ModuleId);
            parameters.Add("@IsActive", request.IsActive);
            var result = await connection.QueryAsync<dynamic>(
                "dbo.SP_GetTrainingContentModules",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var data = result.ToList();

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = data.Count > 0
                    ? "Training content modules retrieved successfully."
                    : "No training content modules found.",
                Data = data
            };
        }



        public async Task<ApiResponse<dynamic>>
            InsertUpdateTrainingTileMasterAsync(
                TrainingTileMasterRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();

            parameters.Add("@TileId", request.TileId);
            parameters.Add("@TileName", request.TileName);
            parameters.Add("@Description", request.Description);
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@CreatedBy", request.CreatedBy);

            var result = await connection.QuerySingleAsync<dynamic>(
                "dbo.SP_InsertUpdateTrainingTileMaster",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return new ApiResponse<dynamic>
            {
                Status = (bool)result.Status ? 1 : 0,
                Message = (string)result.Message,
                Data = new
                {
                    TileId = (int)result.TileId
                }
            };
        }



        public async Task<ApiResponse<dynamic>> GetTrainingTileMasterAsync(
            GetTrainingTileMasterRequest request)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@TileId", request.TileId);
            parameters.Add("@IsActive", request.IsActive);
            var result = await connection.QueryAsync<dynamic>(
                "dbo.SP_GetTrainingTileMaster",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var data = result.ToList();
            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message = data.Count > 0
                    ? "Training tiles fetched successfully."
                    : "No training tiles found.",
                Data = data
            };
        }



        public async Task<dynamic> SaveUpdateTrainingPlanAsync(
            SaveUpdateTrainingPlanRequest request)
        {
            using var connection = _context.CreateConnection();

            var modulesJson = JsonSerializer.Serialize(
                request.Modules ?? new List<TrainingPlanModuleRequest>(),
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

            var parameters = new DynamicParameters();

            parameters.Add("@PlanId", request.PlanId);
            parameters.Add("@TrainingTitle", request.TrainingTitle);
            parameters.Add("@DepartmentId", request.DepartmentId);
            parameters.Add("@TrainerEmployeeId", request.TrainerEmployeeId);
            parameters.Add("@TrainedToEmployeeId", request.TrainedToEmployeeId);
            parameters.Add("@TrainingDescription", request.TrainingDescription);

            parameters.Add("@TrainingType", request.TrainingType);
            parameters.Add("@CategoryId", request.CategoryId);
            parameters.Add("@CategoryName", request.CategoryName);
            parameters.Add("@TrainingPriority", request.TrainingPriority);
            parameters.Add("@TrainingMode", request.TrainingMode);
            parameters.Add("@TrainingProvider", request.TrainingProvider);
            parameters.Add("@TrainingStatus", request.TrainingStatus);

            parameters.Add("@StartDate", request.StartDate.Date);
            parameters.Add("@EndDate", request.EndDate.Date);
            parameters.Add("@TrainingDuration", request.TrainingDuration);
            parameters.Add("@DurationUnit", request.DurationUnit);

            parameters.Add("@LocationVenue", request.LocationVenue);
            parameters.Add("@EstimatedCost", request.EstimatedCost);
            parameters.Add("@PlanYear", request.PlanYear);

            parameters.Add("@AssessmentRequired", request.AssessmentRequired);
            parameters.Add("@CertificationRequired", request.CertificationRequired);
            parameters.Add("@TrainingObjectives", request.TrainingObjectives);
            parameters.Add("@TargetAudience", request.TargetAudience);

            parameters.Add("@Prerequisite", request.Prerequisite);
            parameters.Add("@Remarks", request.Remarks);
            parameters.Add("@PostTrainingEvaluation", request.PostTrainingEvaluation);

            parameters.Add("@EmployeeSelectionType", request.EmployeeSelectionType);
            parameters.Add("@SelectionDepartmentId", request.SelectionDepartmentId);
            parameters.Add("@SelectionDesignationId", request.SelectionDesignationId);

            // New trainee information
            parameters.Add("@NewTraineeName", request.NewTraineeName);
            parameters.Add("@IsExistingEmployee", request.IsExistingEmployee);
            parameters.Add("@MobileNumber", request.MobileNumber);
            parameters.Add("@DOB", request.DOB);

            parameters.Add("@ModulesJson", modulesJson);

            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@CreatedBy", request.CreatedBy);

            var result = await connection.QuerySingleAsync<dynamic>(
                "dbo.SP_SaveUpdateTrainingPlan",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);

            return result;
        }



        public async Task<dynamic> GetTrainingPlansWithModulesAsync(
            TrainingPlansWithModulesRequest request)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@PlanId", request.PlanId);
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@IsExisting", request.IsExisting);
            parameters.Add("@PageNumber", request.PageNumber);
            parameters.Add("@PageSize", request.PageSize);

            var rows = (await connection.QueryAsync(
                "dbo.SP_GetTrainingPlansWithModules",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            int totalRecords = 0;
            int pageNumber = request.PageNumber;
            int pageSize = request.PageSize;
            int totalPages = 0;
            var result = new List<Dictionary<string, object?>>();
            if (rows.Count > 0)
            {
                var firstRow = (IDictionary<string, object>)rows[0];
                totalRecords = Convert.ToInt32(firstRow["TotalRecords"]);
                pageNumber = Convert.ToInt32(firstRow["PageNumber"]);
                pageSize = Convert.ToInt32(firstRow["PageSize"]);
                totalPages = Convert.ToInt32(firstRow["TotalPages"]);
            }

            foreach (var row in rows)
            {
                var item = (IDictionary<string, object>)row;
                var record = new Dictionary<string, object?>();

                foreach (var column in item)
                {
                    // Pagination fields will be returned only once at the top level.
                    if (column.Key is "TotalRecords"
                        or "PageNumber"
                        or "PageSize"
                        or "TotalPages")
                    {
                        continue;
                    }

                    if (column.Key is "ModulesJson" or "Modules")
                    {
                        record["Modules"] = column.Value == null
                            || column.Value == DBNull.Value
                            ? new List<object>()
                            : JsonSerializer.Deserialize<JsonElement>(
                                column.Value.ToString()!);
                    }
                    else
                    {
                        record[column.Key] =
                            column.Value == DBNull.Value ? null : column.Value;
                    }
                }

                result.Add(record);
            }

            return new
            {
                Status = 1,
                Message = "Training plans retrieved successfully.",
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages,
                Data = result
            };
        }





        public async Task<dynamic> UpdateTrainingPlanApprovalAsync(
            UpdateTrainingPlanApprovalRequest request)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@PlanId", request.PlanId);
            parameters.Add("@Status", request.Status);
            parameters.Add("@ApprovedBy", request.ApprovedBy);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.SP_UpdateTrainingPlanApproval",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result ?? new
            {
                Status = 0,
                Message = "No response received from the stored procedure."
            };
        }

        public async Task<ApiResponse<dynamic>> GetTrainingDashboardAsync(
            TrainingDashboardRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@CompanyId", request.CompanyId);
                parameters.Add("@BranchId", request.BranchId);

                using var multi = await connection.QueryMultipleAsync(
                    "dbo.SP_GetTrainingDashboard",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                // Result set 1: Summary cards
                var summary = (await multi.ReadAsync<dynamic>())
                    .ToList();

                // Result set 2: Training categories
                var categories = (await multi.ReadAsync<dynamic>())
                    .ToList();

                // Result set 3: Training status overview
                var statusOverview = (await multi.ReadAsync<dynamic>())
                    .ToList();

                // Result set 4: Department-wise training
                var departmentWise = (await multi.ReadAsync<dynamic>())
                    .ToList();

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Training dashboard fetched successfully.",
                    Data = new
                    {
                        Summary = summary.FirstOrDefault(),
                        Categories = categories,
                        StatusOverview = statusOverview,
                        DepartmentWise = departmentWise
                    }
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = $"Failed to fetch training dashboard: {ex.Message}",
                    Data = null
                };
            }
        }






    }
}