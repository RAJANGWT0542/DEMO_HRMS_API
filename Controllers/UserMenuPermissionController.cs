using Microsoft.AspNetCore.Mvc;
using HRManagement.API.Interfaces;
using HRManagement.API.Models;

namespace HRManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserMenuPermissionController : ControllerBase
    {
        private readonly IMenuPermissionRepository _repository;

        public UserMenuPermissionController(
            IMenuPermissionRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("set-user-menu-permissions")]
        public async Task<IActionResult> SetUserMenuPermissions(
            [FromBody] UserMenuPermissionRequest request)
        {
            if (request.UserId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid UserId is required."
                });
            }

            if (string.IsNullOrWhiteSpace(request.MenuIds))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "MenuIds are required."
                });
            }

            var response =
                await _repository.SetUserMenuPermissions(request);

            return Ok(response);
        }

        [HttpGet("get-user-menu-permissions/{userId:int}")]
        public async Task<IActionResult> GetUserMenuPermissions(int userId)
        {
            if (userId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid UserId is required."
                });
            }

            var response = await _repository.GetUserMenuPermissions(userId);

            return Ok(response);
        }

        [HttpPost("create/update-menu-master")]
        public async Task<IActionResult> SaveMenuMaster(
            [FromBody] MenuMasterRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Request body cannot be null."
                });
            }

            if (string.IsNullOrWhiteSpace(request.MenuKey))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "MenuKey is required."
                });
            }

            if (string.IsNullOrWhiteSpace(request.MenuName))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "MenuName is required."
                });
            }

            if (string.IsNullOrWhiteSpace(request.MenuPath))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "MenuPath is required."
                });
            }

            if (request.MenuId.HasValue && request.MenuId.Value < 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "MenuId cannot be negative."
                });
            }

            var response = await _repository.SaveMenuMaster(request);

            return Ok(response);
        }

        [HttpGet("get-menu-master")]
        public async Task<IActionResult> GetMenuMaster([FromQuery] int? menuId = null)
        {
            var response = await _repository.GetMenuMaster(menuId);

            return Ok(response);
        }


        [HttpPost("delete-menu-master/{menuId:int}")]
        public async Task<IActionResult> DeleteMenuMaster(int menuId)
        {
            if (menuId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid MenuId is required."
                });
            }

            var response = await _repository.DeleteMenuMaster(menuId);

            return Ok(response);
        }
    }
}