using HRManagement.API.Interfaces;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Employee;
using HRManagement.API.Repository;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommonController : ControllerBase
    {
        private readonly ICommonRepository _commonRepository;
        private readonly IAttendanceRepository _attendanceRepository;


        public CommonController(
            ICommonRepository commonRepository,
            IAttendanceRepository attendanceRepository)
        {
            _commonRepository = commonRepository;
            _attendanceRepository = attendanceRepository;
        }

        [HttpGet("GetAddressByPincode")]
        public async Task<IActionResult> GetAddressByPincode([FromQuery] string pincode)
        {
            var request = new GetAddressByPincodeRequest
            {
                Pincode = pincode
            };

            var response = await _commonRepository.GetAddressByPincode(request);

            return Ok(response);
        }


        [HttpGet("GetEmployeeAttendance")]
        public async Task<IActionResult> GetEmployeeAttendance(
        [FromQuery] int employeeId,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
        {
            var request = new GetEmployeeAttendanceRequest
            {
                EmployeeId = employeeId,
                FromDate = fromDate,
                ToDate = toDate
            };

            var response =
                await _attendanceRepository.GetEmployeeAttendance(request);

            return Ok(response);
        }



        [HttpGet("GetEmployeeMonthlyAttendance")]
        public async Task<IActionResult> GetEmployeeMonthlyAttendance(
        [FromQuery] int employeeId,
        [FromQuery] int? month = null,
        [FromQuery] int? year = null)
        {
            var request = new GetEmployeeMonthlyAttendanceRequest
            {
                EmployeeId = employeeId,
                Month = month,
                Year = year
            };

            var response =
                await _attendanceRepository.GetEmployeeMonthlyAttendance(request);

            return Ok(response);
        }

        [HttpGet("GetLeaveTypes")]
        public async Task<IActionResult> GetLeaveTypes()
        {
            var response = await _commonRepository.GetLeaveTypes();
            return Ok(response);
        }


        [HttpGet("GetAllRoles")]
        public async Task<IActionResult> GetAllRoles()
        {
            try
            {
                var response = await _commonRepository.GetAllRoles();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null
                });
            }
        }


        [HttpPost("save-employee-profile-image")]
        public async Task<IActionResult> SaveEmployeeProfileImage(
        [FromBody] SaveEmployeeProfileImageRequest request)
        {
            try
            {
                var result = await _commonRepository
                    .SaveEmployeeProfileImage(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = 0,
                    Message = ex.Message,
                    // Data = (object?)null
                });
            }
        }




    }
}