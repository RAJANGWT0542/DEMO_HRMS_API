using HRManagement.API.Interfaces;
using HRManagement.API.Models.Attendance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    // [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeAttedneceController : ControllerBase
    {
        private readonly IAttendanceRepository _attendanceRepository;

        public EmployeeAttedneceController(IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        [HttpGet("GetTodayAttendance")]
        public async Task<IActionResult> GetTodayAttendance([FromQuery] GetTodayAttendanceRequest request)
        {
            var result = await _attendanceRepository.GetTodayAttendance(request);
            return Ok(result);
        }


    }
}