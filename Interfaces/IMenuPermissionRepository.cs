using HRManagement.API.Models.Common;
using HRManagement.API.Models;

namespace HRManagement.API.Interfaces
{
    public interface IMenuPermissionRepository
    {
        Task<ApiResponse<dynamic>> SetUserMenuPermissions(
            UserMenuPermissionRequest request
        );

        Task<ApiResponse<dynamic>> GetUserMenuPermissions(int userId);

        Task<ApiResponse<dynamic>> GetMenuMaster(int? menuId);

        Task<ApiResponse<dynamic>> SaveMenuMaster(
            MenuMasterRequest request
        );
        Task<ApiResponse<dynamic>> DeleteMenuMaster(int menuId);
    }
}



