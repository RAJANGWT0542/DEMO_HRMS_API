using HRManagement.API.Models.Common;
using HRManagement.API.Models.Company;

namespace HRManagement.API.Interfaces
{
    public interface ICommonRepository
    {
        Task<ApiResponse<dynamic>> GetAddressByPincode(GetAddressByPincodeRequest request);
        Task<ApiResponse<dynamic>> GetLeaveTypes();
    }
}



