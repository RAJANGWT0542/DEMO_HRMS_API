using HRManagement.API.Interfaces;
using HRManagement.API.Models.Holiday;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    // [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class HolidayController : ControllerBase
    {
        private readonly IHolidayRepository _repository;

        public HolidayController(IHolidayRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("GetHolidays")]
        public async Task<IActionResult> GetHolidays([FromBody] GetHolidayRequest request)
        {
            var result = await _repository.GetHolidays(request);
            return Ok(result);
        }


        [HttpPost("GetUpcomingHolidays")]
        public async Task<IActionResult> GetUpcomingHolidays(
        [FromBody] GetUpcomingHolidayRequest request)
        {
            var response = await _repository.GetUpcomingHolidays(request);

            return Ok(response);
        }
    }
}