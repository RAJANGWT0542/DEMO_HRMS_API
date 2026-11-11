using HRManagement.API.Models.Common;
using HRManagement.API.Models.Request;

namespace HRManagement.API.Interfaces
{
    public interface IAssetsRepository
    {
        Task<ApiResponse<dynamic>> CreateAssetCategory(
            AssetCategoryRequest request);

        Task<ApiResponse<dynamic>> UpdateAssetCategory(
            AssetCategoryRequest request);

        Task<ApiResponse<dynamic>> GetAssetCategories();
        Task<ApiResponse<dynamic>> UpdateAssetCategoryStatus(
            UpdateAssetCategoryStatusRequest request);

        Task<ApiResponse<dynamic>> CreateAsset(AssetRequest request);

        Task<ApiResponse<dynamic>> UpdateAsset(AssetRequest request);

        Task<ApiResponse<dynamic>> GetAssets(AssetRequest request);
        Task<ApiResponse<dynamic>> UpdateAssetStatus(AssetStatusRequest request);
        Task<ApiResponse<dynamic>> ManageAssetAllocation(AssetAllocationRequest request);
        Task<ApiResponse<dynamic>> GetAssetDashboardSummary(
            AssetDashboardSummaryRequest request);

        Task<ApiResponse<dynamic>> GetAssetAllocationsByEmployeeIds(
    GetAssetAllocationsByEmployeeIdsRequest request);
    }
}