using HRManagement.API.Interfaces;
using HRManagement.API.Models.Request;
using HRManagement.API.Models.Requests;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeExpenseController : ControllerBase
    {
        private readonly IEmployeeExpenseRepository _repository;

        public EmployeeExpenseController(
            IEmployeeExpenseRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("save_update_expense")]
        public async Task<IActionResult> InsertUpdateEmployeeExpense(
            [FromBody] EmployeeExpenseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response =
                await _repository.InsertUpdateEmployeeExpense(request);

            return Ok(response);
        }


        [HttpGet("get-all-expenses")]
        public async Task<IActionResult> GetEmployeeExpense(
            [FromQuery] GetEmployeeExpenseRequest request)
        {
            var response = await _repository.GetEmployeeExpense(request);

            return Ok(response);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetEmployeeExpenseSummary(
            [FromQuery] EmployeeExpenseSummaryRequest request)
        {
            var response =
                await _repository.GetEmployeeExpenseSummary(request);

            return Ok(response);
        }

        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateEmployeeExpenseStatus(
            [FromBody] UpdateEmployeeExpenseStatusRequest request)
        {
            if (request.ClaimId <= 0)
            {
                return BadRequest(new
                {
                    status = 0,
                    message = "Valid ClaimId is required."
                });
            }

            if (string.IsNullOrWhiteSpace(request.Status))
            {
                return BadRequest(new
                {
                    status = 0,
                    message = "Status is required."
                });
            }

            var response =
                await _repository.UpdateEmployeeExpenseStatus(request);

            return Ok(response);
        }
    }
}