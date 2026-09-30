using HRManagement.API.Interfaces;
using HRManagement.API.Models.Employee;
using HRManagement.API.Models.Holiday;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class Employee360Controller : ControllerBase
    {
        private readonly IEmployee360Repository _repository;

        public Employee360Controller(IEmployee360Repository repository)
        {
            _repository = repository;
        }
        [HttpGet("monthly")]
        public async Task<IActionResult> GetEmployeeDashboardMonthly(
                [FromQuery] int companyId,
                [FromQuery] int branchId,
                [FromQuery] int employeeId,
                [FromQuery] int month,
                [FromQuery] int year)
        {
            var request = new GetEmployeeDashboardMonthlyRequest
            {
                CompanyId = companyId,
                BranchId = branchId,
                EmployeeId = employeeId,
                Month = month,
                Year = year
            };

            var response =
                await _repository.GetEmployeeDashboardMonthlyAsync(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }


        [HttpGet("monthly-attendance-summary")]
        public async Task<IActionResult> GetEmployeeMonthlyAttendanceSummary(
            [FromQuery] int companyId,
            [FromQuery] int branchId,
            [FromQuery] int employeeId,
            [FromQuery] int month,
            [FromQuery] int year)
        {
            var request = new GetEmployee360MonthlyAttendanceRequest
            {
                CompanyId = companyId,
                BranchId = branchId,
                EmployeeId = employeeId,
                Month = month,
                Year = year
            };

            var response =
                await _repository.GetEmployee360MonthlyAttendanceSummaryAsync(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpGet("leave-balance-dashboard")]
        public async Task<IActionResult> GetEmployeeLeaveBalanceDashboard(
            [FromQuery] int companyId,
            [FromQuery] int branchId,
            [FromQuery] int year,
            [FromQuery] int? employeeId = null)
        {
            var request = new GetEmployee360LeaveBalanceDashboardRequest
            {
                CompanyId = companyId,
                BranchId = branchId,
                Year = year,
                EmployeeId = employeeId
            };

            var response =
                await _repository.GetEmployeeLeaveBalanceDashboardAsync(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }




    }
}