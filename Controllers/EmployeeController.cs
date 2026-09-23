using HRManagement.API.Interfaces;
using HRManagement.API.Models.Attendance;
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
        private readonly IAttendanceRepository _attendanceRepository;

        public EmployeeController(IEmployeeRepository employeeRepository, IAttendanceRepository attendanceRepository)
        {
            _employeeRepository = employeeRepository;
            _attendanceRepository = attendanceRepository;
        }
        [HttpGet("GetEmployeeDetails")]
        public async Task<IActionResult> GetEmployeeDetails([FromQuery] int employeeId)
        {
            var request = new EmployeeDetailsRequest
            {
                EmployeeId = employeeId
            };

            var response = await _employeeRepository.GetEmployeeDetails(request);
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

        [HttpPost("GetEmployeeLeaveDashboard")]
        public async Task<IActionResult> GetEmployeeLeaveDashboard([FromBody] GetEmployeeLeaveDashboardRequest request)
        {
            var response = await _employeeRepository.GetEmployeeLeaveDashboard(request);
            return Ok(response);
        }

        [HttpPost("GetEmployeeLeaveStatus")]
        public async Task<IActionResult> GetEmployeeLeaveStatus([FromBody] GetEmployeeLeaveStatusRequest request)
        {
            var response = await _employeeRepository.GetEmployeeLeaveStatus(request);
            return Ok(response);
        }

        [HttpPost("CheckInAttendance")]
        public async Task<IActionResult> CheckInAttendance(
         [FromBody] CheckInAttendanceRequest request)
        {
            var response =
                await _attendanceRepository.CheckInAttendance(request);

            return Ok(response);
        }

        [HttpPost("CheckOutAttendance")]
        public async Task<IActionResult> CheckOutAttendance(
            [FromBody] CheckOutAttendanceRequest request)
        {
            var response =
                await _attendanceRepository.CheckOutAttendance(request);

            return Ok(response);
        }





        [HttpPost("UpdateEmployeeAddress")]
        public async Task<IActionResult> UpdateEmployeeAddress([FromBody] UpdateEmployeeAddressRequest request)
        {
            var response = await _employeeRepository.UpdateEmployeeAddress(request);
            return Ok(response);
        }


        [HttpPost("UpdateEmployeeBankDetails")]
        public async Task<IActionResult> UpdateEmployeeBankDetails([FromBody] UpdateEmployeeBankDetailsRequest request)
        {
            var response = await _employeeRepository.UpdateEmployeeBankDetails(request);
            return Ok(response);
        }



        [HttpPost("InsertEmployeeEducation")]
        public async Task<IActionResult> InsertEmployeeEducation(
         [FromBody] InsertEmployeeEducationRequest request)
        {
            var response =
                await _employeeRepository.InsertEmployeeEducation(request);

            return Ok(response);
        }


        [HttpPost("AddEmployeeDocument")]
        public async Task<IActionResult> AddEmployeeDocument(
        [FromBody] AddEmployeeDocumentRequest request)
        {
            var response = await _employeeRepository.AddEmployeeDocument(request);

            return Ok(response);
        }


        [HttpGet("GetEmployeeEducation")]
        public async Task<IActionResult> GetEmployeeEducation(
        [FromQuery] int employeeId)
        {
            var response = await _employeeRepository.GetEmployeeEducation(
                new GetEmployeeEducationRequest
                {
                    EmployeeId = employeeId
                });

            return Ok(response);
        }



        [HttpGet("GetEmployeeDocuments")]
        public async Task<IActionResult> GetEmployeeDocuments(
        [FromQuery] int employeeId)
        {
            var response = await _employeeRepository.GetEmployeeDocuments(
                new GetEmployeeDocumentsRequest
                {
                    EmployeeId = employeeId
                });

            return Ok(response);
        }


        [HttpPost("SaveEmployeeBankDetails")]
        public async Task<IActionResult> SaveEmployeeBankDetails(
        [FromBody] SaveEmployeeBankDetailsRequest request)
        {
            var response = await _employeeRepository.SaveEmployeeBankDetails(request);

            return Ok(response);
        }



        [HttpGet("GetEmployeeBankDetails")]
        public async Task<IActionResult> GetEmployeeBankDetails(
         [FromQuery] int employeeId)
        {
            var response = await _employeeRepository.GetEmployeeBankDetails(
                employeeId);

            return Ok(response);
        }



        [HttpGet("GetEmployeeUpdatePermissions")]
        public async Task<IActionResult> GetEmployeeUpdatePermissions(
        [FromQuery] int employeeId)
        {
            if (employeeId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "EmployeeId is required."
                });
            }

            var request = new GetEmployeeUpdatePermissionsRequest
            {
                EmployeeId = employeeId
            };

            var response =
                await _employeeRepository.GetEmployeeUpdatePermissions(request);

            return Ok(response);
        }


        [HttpPost("apply-work-from-home")]
        public async Task<IActionResult> ApplyWorkFromHome(
        [FromBody] ApplyWorkFromHomeRequest request)
        {
            try
            {
                var result =
                    await _employeeRepository.ApplyWorkFromHome(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = 0,
                    Message = ex.Message
                });
            }
        }


        [HttpPost("insert-update-document")]
        public async Task<IActionResult> InsertUpdateEmployeeDocument(
        [FromBody] EmployeeDocumentInsertUpdateRequest request)
        {
            try
            {
                var result =
                    await _employeeRepository
                        .InsertUpdateEmployeeDocument(request);

                if (result.Status == 0)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = (object?)null
                });
            }
        }


        [HttpPost("update-personal-details")]
        public async Task<IActionResult> UpdateEmployeePersonalDetails(
        [FromBody] EmployeePersonalDetailsUpdateRequest request)
        {
            try
            {
                var result =
                    await _employeeRepository
                        .UpdateEmployeePersonalDetails(request);

                if (result.Status == 0)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = (object?)null
                });
            }
        }



        [HttpGet("allocated-leave-types")]
        public async Task<IActionResult> GetEmployeeAllocatedLeaveTypes(
        [FromQuery] int employeeId,
        [FromQuery] int? year = null)
        {
            var request = new GetEmployeeAllocatedLeaveTypesRequest
            {
                EmployeeId = employeeId,
                Year = year
            };

            var response =
                await _employeeRepository
                    .GetEmployeeAllocatedLeaveTypesAsync(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            throw new Exception("This is a deliberate test exception to verify log4net is capturing errors!");
        }

        [HttpPost("update-employee")]
        public async Task<IActionResult> UpdateEmployee(
        [FromBody] UpdateEmployeeRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Request is required."
                    });
                }
                if (request.EmployeeId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "EmployeeId is required."
                    });
                }
                if (request.DepartmentId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "DepartmentId is required."
                    });
                }
                if (request.DesignationId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "DesignationId is required."
                    });
                }
                if (string.IsNullOrWhiteSpace(request.FirstName))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "FirstName is required."
                    });
                }
                var response = await _employeeRepository.UpdateEmployeeAsync(request);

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



        [HttpPost("resignation")]
        public async Task<IActionResult> InsertEmployeeResignation(
        [FromBody] InsertEmployeeResignationRequest request)
        {
            var response =
                await _employeeRepository
                    .InsertEmployeeResignationAsync(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }


        [HttpGet("gender-employment-summary")]
        public async Task<IActionResult> GetEmployeeGenderAndTypeSummary(
        [FromQuery] int companyId,
        [FromQuery] int branchId)
        {
            var request = new GetEmployeeGenderAndTypeSummaryRequest
            {
                CompanyId = companyId,
                BranchId = branchId
            };

            var response =
                await _employeeRepository
                    .GetEmployeeGenderAndTypeSummaryAsync(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }


    }
}