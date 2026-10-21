
using HRManagement.API.Models;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Training;

namespace HRManagement.API.Repositories.Interfaces
{
    public interface ITrainingContentModuleRepository
    {
        Task<ApiResponse<dynamic>> SaveTrainingContentModuleAsync(
           TrainingContentModuleRequest request);

        Task<ApiResponse<dynamic>> GetTrainingContentModulesAsync(
            GetTrainingContentModulesRequest request);

        Task<ApiResponse<dynamic>> InsertUpdateTrainingTileMasterAsync(
            TrainingTileMasterRequest request);

        Task<ApiResponse<dynamic>> GetTrainingTileMasterAsync(
        GetTrainingTileMasterRequest request);

        Task<dynamic> SaveUpdateTrainingPlanAsync(
            SaveUpdateTrainingPlanRequest request);

        Task<dynamic> GetTrainingPlansWithModulesAsync(
        TrainingPlansWithModulesRequest request);

        Task<dynamic> UpdateTrainingPlanApprovalAsync(
        UpdateTrainingPlanApprovalRequest request);
        Task<ApiResponse<dynamic>> GetTrainingDashboardAsync(
            TrainingDashboardRequest request);

    }
}
