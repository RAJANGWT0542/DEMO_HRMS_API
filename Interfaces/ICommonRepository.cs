using HRManagement.API.Models.Common;
using HRManagement.API.Models.Company;
using HRManagement.API.Models.Employee;

namespace HRManagement.API.Interfaces
{
    public interface ICommonRepository
    {
        Task<ApiResponse<dynamic>> GetAddressByPincode(GetAddressByPincodeRequest request);
        Task<ApiResponse<dynamic>> GetLeaveTypes();
        Task<ApiResponse<dynamic>> GetAllRoles();
        Task<object> SaveEmployeeProfileImage(SaveEmployeeProfileImageRequest request);



    }
}



