using HRManagement.API.Models.Common;
using HRManagement.API.Models.Company;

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
    }
}