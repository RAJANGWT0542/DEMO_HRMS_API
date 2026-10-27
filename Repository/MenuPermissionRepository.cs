using Dapper;
using System.Data;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using YourProject.Models;
using HRManagement.API.Models.Common;
using HRManagement.API.Models;

namespace HRManagement.API.Repositories
{
    public class MenuPermissionRepository : IMenuPermissionRepository
    {
        private readonly DapperContext _context;

        public MenuPermissionRepository(DapperContext context)
        {
            _context = context;
        }
        public async Task<ApiResponse<dynamic>> SetUserMenuPermissions(
            UserMenuPermissionRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@UserId", request.UserId);
                parameters.Add("@MenuIds", request.MenuIds);
                parameters.Add("@IsAllowed", request.IsAllowed);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_SetUserMenuPermissions",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from stored procedure.",
                        Data = null
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = (int)result.Status,
                    Message = (string)result.Message,
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<dynamic>> GetUserMenuPermissions(int userId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);

                var result = await connection.QueryAsync<dynamic>(
                    "dbo.SP_GetUserMenuPermissions",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                var menus = result.ToList();

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = menus.Count > 0
                        ? "Allowed menus fetched successfully."
                        : "No allowed menus found.",
                    Data = menus
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<dynamic>> GetMenuMaster(int? menuId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@MenuId", menuId);

                string query = @"SELECT MenuId, MenuKey, MenuName, MenuPath, IsActive, CreatedDate
                                 FROM dbo.MenuMaster
                                 WHERE (@MenuId IS NULL OR @MenuId = 0 OR MenuId = @MenuId)
                                 ORDER BY MenuId;";

                var result = (await connection.QueryAsync<dynamic>(query, parameters)).ToList();

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = result.Count > 0
                        ? "Menu master fetched successfully."
                        : "No menu records found.",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<dynamic>> SaveMenuMaster(
            MenuMasterRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@MenuId", request.MenuId);
                parameters.Add("@MenuKey", request.MenuKey);
                parameters.Add("@MenuName", request.MenuName);
                parameters.Add("@MenuPath", request.MenuPath);
                parameters.Add("@Icon", request.Icon);
                parameters.Add("@IsActive", request.IsActive);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_SaveMenuMaster",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from stored procedure.",
                        Data = null
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = (int)result.Status,
                    Message = (string)result.Message,
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null
                };
            }
        }


        public async Task<ApiResponse<dynamic>> DeleteMenuMaster(int menuId)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@MenuId", menuId);
                using var multi = await connection.QueryMultipleAsync(
                    "dbo.SP_DeleteMenuMaster",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                var result = await multi.ReadFirstOrDefaultAsync<dynamic>();
                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from stored procedure.",
                        Data = null
                    };
                }
                var status = (int)result.Status;
                var message = (string)result.Message;
                var returnedMenuId = (int)result.MenuId;
                var assignedUsers = new List<dynamic>();
                if (status == 0 &&
                    message.Contains("assigned to users", StringComparison.OrdinalIgnoreCase))
                {
                    assignedUsers = (await multi.ReadAsync<dynamic>()).ToList();
                }

                return new ApiResponse<dynamic>
                {
                    Status = status,
                    Message = message,
                    Data = new
                    {
                        MenuId = returnedMenuId,
                        AssignedUsers = assignedUsers
                    }
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null
                };
            }
        }




    }
}