using HRManagement.API.Models.Common;
using HRManagement.API.Models.Company;
using HRManagement.API.Models.Employee;
using HRManagement.API.Models.Request;

namespace HRManagement.API.Interfaces
{
    public interface ICommonRepository
    {
        Task<ApiResponse<dynamic>> GetAddressByPincode(GetAddressByPincodeRequest request);
        Task<ApiResponse<dynamic>> GetLeaveTypes();
        Task<ApiResponse<dynamic>> GetAllRoles();
        Task<object> SaveEmployeeProfileImage(SaveEmployeeProfileImageRequest request);
        Task<ApiResponse<dynamic>> UpdateRole(UpdateRoleRequest request);



    }
}



