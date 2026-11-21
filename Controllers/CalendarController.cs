using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Calendar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalendarController : ControllerBase
    {
        private readonly ICalendarRepository _calendarRepository;

        public CalendarController(ICalendarRepository calendarRepository)
        {
            _calendarRepository = calendarRepository;
        }

        [HttpPost("GetEvents")]
        public async Task<IActionResult> GetEvents([FromBody] GetCalendarEventsRequest request)
        {
            var response = await _calendarRepository.GetCalendarEventsAsync(request);
            return Ok(response);
        }

        [HttpGet("GetEvents")]
        public async Task<IActionResult> GetEventsQuery(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] string? category,
            [FromQuery] string? source,
            [FromQuery] int? companyId,
            [FromQuery] int? branchId,
            [FromQuery] int? departmentId,
            [FromQuery] int? employeeId)
        {
            var request = new GetCalendarEventsRequest
            {
                StartDate = startDate,
                EndDate = endDate,
                Category = category,
                Source = source,
                CompanyId = companyId,
                BranchId = branchId,
                DepartmentId = departmentId,
                EmployeeId = employeeId
            };

            var response = await _calendarRepository.GetCalendarEventsAsync(request);
            return Ok(response);
        }

        [HttpPost("CreateEvent")]
        public async Task<IActionResult> CreateEvent([FromBody] CreateCalendarEventRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { Status = 0, Message = "Invalid request payload." });
            }

            var response = await _calendarRepository.CreateCalendarEventAsync(request);
            return Ok(response);
        }

        [HttpPut("UpdateEvent/{id}")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] CreateCalendarEventRequest request)
        {
            if (request == null || id <= 0)
            {
                return BadRequest(new { Status = 0, Message = "Invalid event ID or payload." });
            }

            var response = await _calendarRepository.UpdateCalendarEventAsync(id, request);
            return Ok(response);
        }

        [HttpDelete("DeleteEvent/{id}")]
        public async Task<IActionResult> DeleteEvent(int id, [FromQuery] int? employeeId)
        {
            if (id <= 0)
            {
                return BadRequest(new { Status = 0, Message = "Invalid event ID." });
            }

            var response = await _calendarRepository.DeleteCalendarEventAsync(id, employeeId);
            return Ok(response);
        }

        [HttpGet("GetAlerts")]
        public async Task<IActionResult> GetAlerts(
            [FromQuery] int? employeeId,
            [FromQuery] int? companyId,
            [FromQuery] int? branchId)
        {
            var response = await _calendarRepository.GetUpcomingAlertsAsync(employeeId, companyId, branchId);
            return Ok(response);
        }

        [HttpGet("ExportIcs/{id}")]
        public async Task<IActionResult> ExportIcs(int id)
        {
            if (id <= 0) return BadRequest();

            var icsContent = await _calendarRepository.ExportIcsCalendarAsync(id);
            if (string.IsNullOrEmpty(icsContent))
            {
                return NotFound("Event not found or failed to generate ICS.");
            }

            var bytes = Encoding.UTF8.GetBytes(icsContent);
            return File(bytes, "text/calendar", $"event-{id}.ics");
        }
    }
}
