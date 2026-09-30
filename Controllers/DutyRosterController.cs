using HRManagement.API.Interfaces;
using HRManagement.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/duty-roster")]
    public class DutyRosterController : ControllerBase
    {
        private readonly IDutyRosterRepository _repository;
        public DutyRosterController(
            IDutyRosterRepository repository)
        {
            _repository = repository;
        }
        [HttpGet("duty-roster")]
        public async Task<IActionResult> GetDutyRoster(
        [FromQuery] int companyId,
        [FromQuery] int branchId,
        [FromQuery] int year,
        [FromQuery] int month,
        [FromQuery] int? departmentId = null)
        {
            try
            {
                if (companyId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CompanyId is required."
                    });
                }

                if (branchId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "BranchId is required."
                    });
                }

                if (year < 2000)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Invalid year."
                    });
                }

                if (month < 1 || month > 12)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Month must be between 1 and 12."
                    });
                }

                if (departmentId.HasValue && departmentId.Value <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Invalid DepartmentId."
                    });
                }

                var request = new DutyRosterRequest
                {
                    CompanyId = companyId,
                    BranchId = branchId,
                    Year = year,
                    Month = month,
                    DepartmentId = departmentId
                };

                var result = await _repository.GetDutyRosterAsync(request);

                return Ok(new
                {
                    status = 1,
                    message = "Duty roster fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        status = 0,
                        message = "Error while fetching duty roster.",
                        error = ex.Message
                    }
                );
            }
        }

        [HttpGet("department-employee-head-count")]
        public async Task<IActionResult> GetDepartmentEmployeeCount(
        [FromQuery] int companyId,
        [FromQuery] int branchId)
        {
            try
            {
                if (companyId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CompanyId is required."
                    });
                }

                if (branchId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "BranchId is required."
                    });
                }
                var result =
                    await _repository.GetDepartmentEmployeeCountAsync(
                        companyId,
                        branchId
                    );

                return Ok(new
                {
                    status = 1,
                    message = "Department employee count fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        status = 0,
                        message = "Error while fetching department employee count.",
                        error = ex.Message
                    }
                );
            }
        }
    }
}