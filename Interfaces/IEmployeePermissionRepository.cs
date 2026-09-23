using HRManagement.API.Models.EmployeePermission;

namespace HRManagement.API.Interfaces
{
    public interface IEmployeePermissionRepository
    {
        Task<dynamic?> UpdateEmployeePermissionAsync(
            UpdateEmployeePermissionRequest request,
            int modifiedBy
        );
    }
}