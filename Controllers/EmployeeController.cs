using HRManagement.API.Interfaces;
using HRManagement.API.Models;
using HRManagement.API.Models.Employee;
using HRManagement.API.Models.Leave;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        [HttpPost("GetEmployeeDetails")]
        public async Task<IActionResult> GetEmployeeDetails(EmployeeDetailsRequest request)
        {
            var response = await _employeeRepository.GetEmployeeDetails(request);

            return Ok(response);
        }

        [HttpPost("GetEmployees")]
        public async Task<IActionResult> GetEmployees(EmployeeFilterRequest request)
        {
            var response = await _employeeRepository.GetEmployees(request);

            return Ok(response);
        }

        [HttpPost("GetEmployeeAttendanceDetails")]
        public async Task<IActionResult> GetEmployeeAttendanceDetails(EmployeeDetailsRequest request)
        {
            var response = await _employeeRepository.GetEmployeeAttendanceDetails(request);
            return Ok(response);
        }

        [HttpPost("GetAppliedLeaves")]
        public async Task<IActionResult> GetAppliedLeaves(GetAppliedLeaveRequest request)
        {
            var response = await _employeeRepository.GetAppliedLeaves(request);
            return Ok(response);
        }
        [HttpPost("ApplyEmployeeLeave")]
        public async Task<IActionResult> ApplyEmployeeLeave([FromBody] ApplyLeaveRequest request)
        {
            var response = await _employeeRepository.ApplyEmployeeLeave(request);
            return Ok(response);
        }

        [HttpPost("AllocateEmployeeLeave")]
        public async Task<IActionResult> AllocateEmployeeLeave([FromBody] AllocateEmployeeLeaveRequest request)
        {
            var response = await _employeeRepository.AllocateEmployeeLeave(request);
            return Ok(response);
        }


        [HttpPost("GetEmployeeLeaveDashboard")]
        public async Task<IActionResult> GetEmployeeLeaveDashboard(
        [FromBody] GetEmployeeLeaveDashboardRequest request)
        {
            var response = await _employeeRepository.GetEmployeeLeaveDashboard(request);
            return Ok(response);
        }

        [HttpPost("ApproveRejectLeave")]
        public async Task<IActionResult> ApproveRejectLeave([FromBody] ApproveRejectLeaveRequest request)
        {
            var response = await _employeeRepository.ApproveRejectLeave(request);
            return Ok(response);
        }


        [HttpPost("GetEmployeeLeaveStatus")]
        public async Task<IActionResult> GetEmployeeLeaveStatus([FromBody] GetEmployeeLeaveStatusRequest request)
        {
            var response = await _employeeRepository.GetEmployeeLeaveStatus(request);
            return Ok(response);
        }
    }
}