using HRManagement.API.Interfaces;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Employee;
using HRManagement.API.Models.Request;
using HRManagement.API.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    // [Authorize]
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


        [HttpGet("monthly-all")]
        public async Task<IActionResult> GetAllEmployeeMonthlyAttendance(
        [FromQuery] int companyId,
        [FromQuery] int branchId,
        [FromQuery] int? month = null,
        [FromQuery] int? year = null,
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

                if (month.HasValue &&
                    (month.Value < 1 || month.Value > 12))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Month must be between 1 and 12."
                    });
                }
                if (year.HasValue &&
                    (year.Value < 2000 || year.Value > 2100))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Invalid year."
                    });
                }

                if (departmentId.HasValue &&
                    departmentId.Value <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Invalid DepartmentId."
                    });
                }
                var response =
                    await _attendanceRepository
                        .GetAllEmployeeMonthlyAttendanceAsync(
                            companyId,
                            branchId,
                            month,
                            year,
                            departmentId
                        );

                if (response.Status == 0)
                {
                    return BadRequest(response);
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        status = 0,
                        message = ex.Message
                    }
                );
            }
        }


        [HttpPost("UpdateRole")]
        public async Task<IActionResult> UpdateRole(
            [FromBody] UpdateRoleRequest request)
        {
            var response =
                await _commonRepository.UpdateRole(request);

            return Ok(response);
        }



        [HttpGet("GetEmployeeAttendanceVideos")]
        public async Task<IActionResult> GetEmployeeAttendanceVideos(
        [FromQuery] GetEmployeeAttendanceVideosRequest request)
        {
            var response = await _attendanceRepository
                .GetEmployeeAttendanceVideos(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }












    }
}