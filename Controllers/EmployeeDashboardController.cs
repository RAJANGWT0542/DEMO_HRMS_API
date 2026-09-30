using HRManagement.API.Interfaces;
using HRManagement.API.Models.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeDashboardController : ControllerBase
    {
        private readonly IEmployeeDashboardRepository _repository;

        public EmployeeDashboardController(IEmployeeDashboardRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("GetDashboard")]
        public async Task<IActionResult> GetDashboard(GetEmployeeDashboardRequest request)
        {
            var result = await _repository.GetEmployeeDashboard(request);
            return Ok(result);
        }
    }
}