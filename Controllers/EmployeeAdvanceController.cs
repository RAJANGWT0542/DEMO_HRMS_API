using Microsoft.AspNetCore.Mvc;
using HRManagement.API.Interfaces;
using HRManagement.API.Models;

namespace HRManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeAdvanceController : ControllerBase
    {
        private readonly IEmployeeAdvanceRepository _repository;

        public EmployeeAdvanceController(
            IEmployeeAdvanceRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("get-advance-dashboard")]
        public async Task<IActionResult> GetDashboard(
            [FromQuery] EmployeeAdvanceDashboardRequest request)
        {
            try
            {
                if (request.FinancialYearStart.HasValue &&
                    (request.FinancialYearStart.Value < 1900 ||
                     request.FinancialYearStart.Value > 9998))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Invalid financial year."
                    });
                }

                var result =
                    await _repository.GetEmployeeAdvanceDashboardAsync(
                        request);

                if (result == null)
                {
                    return NotFound(new
                    {
                        status = 0,
                        message = "Dashboard data not found."
                    });
                }

                return Ok(new
                {
                    status = 1,
                    message = "Employee advance dashboard fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while fetching the dashboard.",
                    error = ex.Message
                });
            }
        }

        [HttpGet("pending-requests")]
        public async Task<IActionResult> GetPendingRequests(
            [FromQuery] int? FinancialYearStart = null,
            [FromQuery] int? EmployeeId = null,
            [FromQuery] int? DepartmentId = null)
        {
            try
            {
                int financialYear = FinancialYearStart ??
                    (DateTime.Now.Month >= 4
                        ? DateTime.Now.Year
                        : DateTime.Now.Year - 1);

                if (financialYear < 1900 || financialYear > 9998)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Invalid financial year."
                    });
                }

                var result =
                    await _repository.GetPendingAdvanceRequestsAsync(
                        financialYear,
                        EmployeeId,
                        DepartmentId);

                var records = result.ToList();

                return Ok(new
                {
                    status = 1,
                    message = records.Count > 0
                        ? "Pending advance requests fetched successfully."
                        : "No pending advance requests found.",
                    financialYear = $"FY {financialYear}-{(financialYear + 1) % 100:00}",
                    totalRecords = records.Count,
                    data = records
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while fetching pending requests.",
                    error = ex.Message
                });
            }
        }

        [HttpGet("approved-requests")]
        public async Task<IActionResult> GetApprovedRequests(
            [FromQuery] int? FinancialYearStart = null,
            [FromQuery] int? EmployeeId = null,
            [FromQuery] int? DepartmentId = null)
        {
            try
            {
                int financialYear = FinancialYearStart ??
                    (DateTime.Now.Month >= 4
                        ? DateTime.Now.Year
                        : DateTime.Now.Year - 1);

                if (financialYear < 1900 || financialYear > 9998)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Invalid financial year."
                    });
                }

                var result =
                    await _repository.GetApprovedAdvanceRequestsAsync(
                        financialYear,
                        EmployeeId,
                        DepartmentId);

                var records = result.ToList();

                return Ok(new
                {
                    status = 1,
                    message = "Approved advance requests fetched successfully.",
                    financialYear =
                        $"FY {financialYear}-{(financialYear + 1) % 100:00}",
                    totalRecords = records.Count,
                    data = records
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "Failed to fetch approved advance requests.",
                    error = ex.Message
                });
            }
        }



        [HttpPost("record-repayment")]
        public async Task<IActionResult> RecordAdvanceRepayment(
            [FromBody] RecordAdvanceRepaymentRequest request)
        {
            try
            {
                if (request.RepaymentId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Valid RepaymentId is required."
                    });
                }

                if (request.PaymentAmount <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Payment amount must be greater than zero."
                    });
                }

                if (request.PaidDate.HasValue &&
                    request.PaidDate.Value.Date > DateTime.Today)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "PaidDate cannot be in the future."
                    });
                }

                var result = await _repository.RecordAdvanceRepaymentAsync(request);

                if (result == null)
                {
                    return StatusCode(500, new
                    {
                        status = 0,
                        message = "No response received from the repayment procedure."
                    });
                }

                if ((int)result.Status == 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = (string?)result.Message
                            ?? "Unable to record repayment."
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while recording the repayment.",
                    details = ex.Message
                });
            }
        }


        [HttpGet("salary-summary/{employeeId:int}")]
        public async Task<IActionResult> GetEmployeeAdvanceSalarySummary(
            int employeeId)
        {
            try
            {
                if (employeeId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Valid EmployeeId is required."
                    });
                }

                var result =
                    await _repository.GetEmployeeAdvanceSalarySummaryAsync(
                        employeeId);

                if (result.EmployeeSummary == null)
                {
                    return NotFound(new
                    {
                        status = 0,
                        message = "Employee salary summary not found."
                    });
                }

                return Ok(new
                {
                    status = 1,
                    message = "Employee advance salary summary fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while fetching employee salary summary.",
                    details = ex.Message
                });
            }
        }





        [HttpGet("current-month-advance")]
        public async Task<IActionResult> GetEmployeeCurrentMonthAdvance(
            [FromQuery] int employeeId)
        {
            try
            {
                if (employeeId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Valid EmployeeId is required."
                    });
                }

                var request = new EmployeeCurrentMonthAdvanceRequest
                {
                    EmployeeId = employeeId
                };

                var result = await _repository
                    .GetEmployeeCurrentMonthAdvanceAsync(request);

                return Ok(new
                {
                    status = 1,
                    message = "Employee advance details retrieved successfully.",
                    data = result
                });
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                return BadRequest(new
                {
                    status = 0,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while retrieving employee advance details.",
                    error = ex.Message
                });
            }
        }






    }
}