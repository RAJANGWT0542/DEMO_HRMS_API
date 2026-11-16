using System.Text.Json;
using HRManagement.API.Interfaces;
using HRManagement.API.Models;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Employee;
using HRManagement.API.Models.Leave;
using log4net.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    // [Authorize]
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
        public async Task<IActionResult> GetEmployeeAttendanceDetails(
             [FromBody] EmployeeDetailsRequest request)
        {
            var response = await _employeeRepository
                .GetEmployeeAttendanceDetails(request);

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

        [HttpGet("check-client-side-allowed")]
        public async Task<IActionResult> CheckClientSideEmployeeAllowed(
                [FromQuery] int employeeId)
        {
            try
            {
                if (employeeId <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "EmployeeId is required.",
                        Data = null
                    });
                }

                var result = await _employeeRepository
                    .CheckClientSideEmployeeAllowedAsync(employeeId);

                return Ok(new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Client side permission checked successfully.",
                    Data = result
                });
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


        [HttpPost("add-overtime-permission")]
        public async Task<IActionResult> AddEmployeeOvertimeAllowed(
        [FromBody] AddEmployeeOvertimeAllowedRequest request)
        {
            try
            {
                if (request.EmployeeId <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "EmployeeId is required.",
                        Data = null
                    });
                }

                if (request.PermissionDate == default)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "PermissionDate is required.",
                        Data = null
                    });
                }

                if (string.IsNullOrWhiteSpace(request.PermissionType))
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "PermissionType is required.",
                        Data = null
                    });
                }

                if (request.CreatedBy <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "CreatedBy is required.",
                        Data = null
                    });
                }

                var result = await _employeeRepository.AddEmployeeOvertimeAllowedAsync(request);
                return Ok(new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Overtime permission added successfully.",
                    Data = result
                });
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


        [HttpGet("check-attendance-allowed")]
        public async Task<IActionResult> CheckEmployeeAttendanceAllowed(
            [FromQuery] int? employeeId = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                if (fromDate.HasValue &&
                    toDate.HasValue &&
                    fromDate.Value.Date > toDate.Value.Date)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "FromDate cannot be greater than ToDate.",
                        Data = null
                    });
                }

                var result = await _employeeRepository.CheckEmployeeAttendanceAllowedAsync(employeeId, fromDate, toDate);

                return Ok(new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Attendance permission data fetched successfully.",
                    Data = result
                });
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



        [HttpPost("add-app-version")]
        public async Task<IActionResult> AddAppVersion(
            [FromBody] AppVersionRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Request data is required.",
                        Data = null
                    });
                }

                if (string.IsNullOrWhiteSpace(request.Platform))
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Platform is required.",
                        Data = null
                    });
                }

                if (request.VersionCode <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "VersionCode must be greater than 0.",
                        Data = null
                    });
                }

                if (string.IsNullOrWhiteSpace(request.VersionName))
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "VersionName is required.",
                        Data = null
                    });
                }

                var result = await _employeeRepository
                    .AddAppVersionAsync(request);

                return Ok(new ApiResponse<dynamic>
                {
                    Status = result?.Status ?? 0,
                    Message = result?.Message ?? "Unable to save app version.",
                    Data = result
                });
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



        [HttpGet("latest-app-version")]
        public async Task<IActionResult> GetLatestAppVersion(
            [FromQuery] string platform)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(platform))
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Platform is required.",
                        Data = null
                    });
                }

                var result = await _employeeRepository
                    .GetLatestAppVersionAsync(platform);

                if (result == null)
                {
                    return NotFound(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = $"No active version found for {platform}.",
                        Data = null
                    });
                }

                return Ok(new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Latest app version fetched successfully.",
                    Data = result
                });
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


        [HttpGet("employee-360")]
        public async Task<IActionResult> GetEmployee60(
                [FromQuery] int employeeId,
                [FromQuery] int month,
                [FromQuery] int year)
        {
            var request = new GetEmployee60Request
            {
                EmployeeId = employeeId,
                Month = month,
                Year = year
            };

            var response =
                await _employeeRepository.GetEmployee60Async(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }



        [HttpGet("eligibility/{employeeId:int}")]
        public async Task<IActionResult> GetEmployeeAdvanceEligibility(
            int employeeId)
        {
            if (employeeId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "A valid EmployeeId is required."
                });
            }

            try
            {
                var result = await _employeeRepository.GetEmployeeAdvanceEligibilityAsync(
                        employeeId);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Employee advance eligibility details not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Employee advance eligibility fetched successfully.",
                    data = result
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while fetching employee advance eligibility."
                });
            }
        }



        [HttpPost("GetEmployeeLeaveRequests")]
        public async Task<IActionResult> GetEmployeeLeaveRequests(
            [FromBody] EmployeeLeaveRequest request)
        {
            var result = await _employeeRepository.GetEmployeeLeaveRequestsAsync(request);
            return Ok(result);
        }



        [HttpPost("save-vaccine")]
        public async Task<IActionResult> SaveEmployeeVaccineMaster(
            [FromBody] SaveEmployeeVaccineMasterRequest request)
        {
            try
            {
                var result =
                    await _employeeRepository.SaveEmployeeVaccineMasterAsync(request);

                if (result == null)
                {
                    return StatusCode(500, new
                    {
                        status = 0,
                        message = "No response received from database."
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while saving the vaccine.",
                    error = ex.Message
                });
            }
        }



        [HttpGet("get-vaccines")]
        public async Task<IActionResult> GetEmployeeVaccineMaster(
            [FromQuery] int? vaccineId = null,
            [FromQuery] bool? isActive = null)
        {
            try
            {
                var result = await _employeeRepository.GetEmployeeVaccineMasterAsync(
                    vaccineId,
                    isActive);

                return Ok(new
                {
                    status = 1,
                    message = "Vaccine records retrieved successfully.",
                    data = result
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while retrieving vaccine records."
                });
            }
        }

        [HttpPost("save-employee-vaccinated")]
        public async Task<IActionResult> SaveEmployeeVaccination(
            [FromBody] SaveEmployeeVaccinationRequest request)
        {
            try
            {
                var result =
                    await _employeeRepository.SaveEmployeeVaccinationAsync(request);

                if (result == null)
                {
                    return StatusCode(500, new
                    {
                        status = 0,
                        message = "No response received from database."
                    });
                }

                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while saving employee vaccination."
                });
            }
        }



        [HttpPost("UpdateEmployeeAllowSelfie")]
        public async Task<IActionResult> UpdateEmployeeAllowSelfie(
            [FromBody] UpdateEmployeeAllowSelfieRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.EmployeeIds))
            {
                return BadRequest(new
                {
                    status = 0,
                    message = "EmployeeIds is required."
                });
            }

            var result = await _employeeRepository
                .UpdateEmployeeAllowSelfie(request);

            return Ok(result);
        }


        [HttpGet("GetEmployeeAllowSelfie")]
        public async Task<IActionResult> GetEmployeeAllowSelfie(
            [FromQuery] int employeeId)
        {
            if (employeeId <= 0)
            {
                return BadRequest(new
                {
                    status = 0,
                    message = "Valid EmployeeId is required."
                });
            }

            var result = await _employeeRepository
                .GetEmployeeAllowSelfie(employeeId);

            if (result == null)
            {
                return NotFound(new
                {
                    status = 0,
                    message = "Employee not found."
                });
            }

            return Ok(result);
        }



        [HttpPost("SaveEmployeeExperience")]
        public async Task<IActionResult> SaveEmployeeExperience(
            [FromBody] SaveEmployeeExperienceRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Invalid request.",
                    Data = null
                });
            }

            if (request.EmployeeId <= 0)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Please provide a valid EmployeeId.",
                    Data = null
                });
            }

            if (string.IsNullOrWhiteSpace(request.CompanyName))
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "CompanyName is required.",
                    Data = null
                });
            }

            if (request.ExperienceId.HasValue && request.ExperienceId.Value < 0)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Invalid ExperienceId.",
                    Data = null
                });
            }

            if (request.FromDate.HasValue &&
                request.ToDate.HasValue &&
                request.FromDate.Value.Date > request.ToDate.Value.Date)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "FromDate cannot be greater than ToDate.",
                    Data = null
                });
            }

            if (request.LastSalary.HasValue && request.LastSalary.Value < 0)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "LastSalary cannot be negative.",
                    Data = null
                });
            }

            if (request.ExperienceId.GetValueOrDefault() == 0 &&
                (!request.CreatedBy.HasValue || request.CreatedBy <= 0))
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Valid CreatedBy is required when inserting.",
                    Data = null
                });
            }

            if (request.ExperienceId.GetValueOrDefault() > 0 &&
                (!request.ModifiedBy.HasValue || request.ModifiedBy <= 0))
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Valid ModifiedBy is required when updating.",
                    Data = null
                });
            }

            var response = await _employeeRepository
                .SaveEmployeeExperienceAsync(request);

            return response.Status == 1
                ? Ok(response)
                : BadRequest(response);
        }


        [HttpGet("employee-experience")]
        public async Task<IActionResult> GetEmployeeExperience(
        [FromQuery] int companyId,
        [FromQuery] string? branchIds = null,
        [FromQuery] string? departmentIds = null,
        [FromQuery] int? employeeId = null)
        {
            if (companyId <= 0)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Please provide a valid CompanyId.",
                    Data = null
                });
            }

            // Validate BranchIds
            if (!string.IsNullOrWhiteSpace(branchIds))
            {
                var validBranchIds = branchIds
                    .Split(',')
                    .All(id => int.TryParse(id.Trim(), out var value) && value > 0);

                if (!validBranchIds)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Invalid BranchIds. Provide comma-separated positive integer IDs.",
                        Data = null
                    });
                }
            }

            // Validate DepartmentIds
            if (!string.IsNullOrWhiteSpace(departmentIds))
            {
                var validDepartmentIds = departmentIds
                    .Split(',')
                    .All(id => int.TryParse(id.Trim(), out var value) && value > 0);

                if (!validDepartmentIds)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Invalid DepartmentIds. Provide comma-separated positive integer IDs.",
                        Data = null
                    });
                }
            }

            if (employeeId.HasValue && employeeId.Value <= 0)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Invalid EmployeeId.",
                    Data = null
                });
            }

            var request = new GetEmployeeExperienceRequest
            {
                CompanyId = companyId,
                BranchIds = branchIds,
                DepartmentIds = departmentIds,
                EmployeeId = employeeId
            };

            var response = await _employeeRepository.GetEmployeeExperienceAsync(request);

            return response.Status == 1
                ? Ok(response)
                : BadRequest(response);
        }


        [HttpPost("delete-employee-experience")]
        public async Task<IActionResult> DeleteEmployeeExperience(
        [FromBody] DeleteEmployeeExperienceRequest request)
        {
            if (request.ExperienceId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid ExperienceId is required."
                });
            }

            var response = await _employeeRepository
                .DeleteEmployeeExperienceAsync(request);

            return Ok(response);
        }


        [HttpPost("update-employee-document-verification")]
        public async Task<IActionResult> UpdateEmployeeDocumentVerification(
    [FromBody] UpdateEmployeeDocumentVerificationRequest request)
        {
            if (request.DocumentId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid DocumentId is required."
                });
            }

            if (request.ModifiedBy <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid ModifiedBy is required."
                });
            }

            var response = await _employeeRepository
                .UpdateEmployeeDocumentVerificationAsync(request);

            return Ok(response);
        }


        [HttpGet("get-all-leave-types")]
        public async Task<IActionResult> GetEmployeeAllLeaveTypes(
    [FromQuery] GetEmployeeAllLeaveTypesRequest request)
        {
            if (request.EmployeeId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid EmployeeId is required.",
                    Data = (object?)null
                });
            }

            var result = await _employeeRepository.GetEmployeeAllLeaveTypes(request);

            return Ok(result);
        }





    }
}