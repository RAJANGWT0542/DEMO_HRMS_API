using HRManagement.API.Models.Common;
using HRManagement.API.Models.Company;
using HRManagement.API.Models.Request;

namespace HRManagement.API.Interfaces
{
    public interface ICompanyRepository
    {
        Task<ApiResponse<dynamic>> AddCompany(AddCompanyRequest request);
        Task<ApiResponse<dynamic>> AddBranch(AddBranchRequest request);
        Task<ApiResponse<dynamic>> AddDepartment(AddDepartmentRequest request);
        Task<ApiResponse<dynamic>> AddDesignation(AddDesignationRequest request);
        Task<ApiResponse<dynamic>> AddRole(AddRoleRequest request);
        Task<ApiResponse<dynamic>> AddShift(AddShiftRequest request);
        Task<List<dynamic>> GetShiftsAsync(bool? isActive);
        Task<ApiResponse<dynamic>> GetAllCompanyAsync();
        Task<ApiResponse<dynamic>> UpdateShift(UpdateShiftRequest request);
        Task<ApiResponse<dynamic>> UpdateDesignation(UpdateDesignationRequest request);
        Task<ApiResponse<dynamic>> UpdateDepartment(UpdateDepartmentRequest request);
        Task<ApiResponse<dynamic>> UpdateBranch(UpdateBranchRequest request);
        Task<ApiResponse<dynamic>> UpdateBranchGeoLocationService(
            UpdateBranchGeoLocationServiceRequest request
        );


    }
}