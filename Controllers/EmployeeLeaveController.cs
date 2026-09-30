using HRManagement.API.Interfaces;
using HRManagement.API.Models.EmployeeLeave;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeLeaveController : ControllerBase
    {
        private readonly IEmployeeLeaveRepository _repository;

        public EmployeeLeaveController(IEmployeeLeaveRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("GetRecentLeaveRequests")]
        public async Task<IActionResult> GetRecentLeaveRequests([FromBody] GetEmployeeRecentLeaveRequest request)
        {
            var result = await _repository.GetEmployeeRecentLeaveRequests(request);
            return Ok(result);
        }
    }
}