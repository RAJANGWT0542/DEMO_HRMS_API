using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using HRManagement.API.Models.Employee;
using HRManagement.Interfaces;
using HRManagement.Models;

namespace HRManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeSalarySlipPasswordController : ControllerBase
    {
        private readonly IEmployeeSalarySlipPasswordRepository _repository;
        private readonly ILogger<EmployeeSalarySlipPasswordController> _logger;

        public EmployeeSalarySlipPasswordController(
            IEmployeeSalarySlipPasswordRepository repository,
            ILogger<EmployeeSalarySlipPasswordController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        [HttpPost("save-update")]
        public async Task<IActionResult> SaveUpdate(
            [FromBody] SaveEmployeeSalarySlipPasswordRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _repository
                    .SaveUpdateEmployeeSalarySlipPasswordAsync(request);

                return Ok(result);
            }
            catch (SqlException ex) when (
                ex.Number >= 50000 && ex.Number <= 50099)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error saving salary slip password for EmployeeIds {EmployeeIds}",
                    request.EmployeeIds);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to save salary slip password."
                });
            }
        }

        [HttpPost("save-update-master")]
        public async Task<IActionResult> SaveUpdateMaster(
        [FromBody] SaveSalarySlipMasterPasswordRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _repository
                    .SaveUpdateSalarySlipMasterPasswordAsync(request);

                return Ok(result);
            }
            catch (SqlException ex) when (
                ex.Number >= 50000 && ex.Number <= 50099)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error saving salary slip master password.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to save master password."
                });
            }
        }



        [HttpPost("validate-password")]
        public async Task<IActionResult> ValidatePassword(
    [FromQuery] int employeeId,
    [FromQuery] string password)
        {
            if (employeeId <= 0 || string.IsNullOrWhiteSpace(password))
            {
                return BadRequest(new
                {
                    IsValid = false,
                    Message = "EmployeeId and password are required."
                });
            }

            try
            {
                var result = await _repository
                    .ValidateSalarySlipPasswordAsync(employeeId, password);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating salary slip password.");

                return StatusCode(500, new
                {
                    IsValid = false,
                    Message = "Unable to validate password."
                });
            }
        }
    }
}