using HRManagement.API.Interfaces;
using HRManagement.API.Models;
using HRManagement.API.Models.AdminHR;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Branch;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Department;
using HRManagement.API.Models.Designation;
using HRManagement.API.Models.Employee;
using HRManagement.API.Models.EmployeePermission;
using HRManagement.API.Models.Leave;
using HRManagement.API.Models.OTP;
using HRManagement.API.Models.Request;
using HRManagement.API.Models.Requests;
using HRManagement.API.Repository;
using HRManagement.API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HRManagement.API.Controllers
{
    // [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AdminHrController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IHtmlToPdfService _htmlToPdfService;
        private readonly IAdminHRRepository _adminHrRepository;
        private readonly INotificationRepository _notificationRepository;

        private readonly FirebaseNotificationService _firebaseNotificationService;
        private readonly IEmployeePermissionRepository _repository;

        public AdminHrController(
        IEmployeeRepository employeeRepository,
        IHtmlToPdfService htmlToPdfService,
        IAdminHRRepository adminHrRepository,
        INotificationRepository notificationRepository,
        FirebaseNotificationService firebaseNotificationService,
        IEmployeePermissionRepository repository)
        {
            _employeeRepository = employeeRepository;
            _htmlToPdfService = htmlToPdfService;
            _adminHrRepository = adminHrRepository;
            _notificationRepository = notificationRepository;
            _firebaseNotificationService = firebaseNotificationService;
            _repository = repository;
        }

        [HttpPost("GetEmployees")]
        public async Task<IActionResult> GetEmployees(EmployeeFilterRequest request)
        {
            var response = await _employeeRepository.GetEmployees(request);
            return Ok(response);
        }

        [HttpPost("AllocateEmployeeLeave")]
        public async Task<IActionResult> AllocateEmployeeLeave([FromBody] AllocateEmployeeLeaveRequest request)
        {
            var response = await _employeeRepository.AllocateEmployeeLeave(request);
            return Ok(response);
        }

        [HttpPost("ApproveRejectLeave")]
        public async Task<IActionResult> ApproveRejectLeave(
    [FromBody] ApproveRejectLeaveRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "Request is required."
                    });
                }

                var response =
                    await _employeeRepository.ApproveRejectLeave(request);

                if (response == null || response.Status == 0)
                {
                    return Ok(response);
                }

                // Get EmployeeId from leave application
                var employeeId =
      await _notificationRepository.GetEmployeeIdByLeaveApplication(
          request.LeaveApplicationId);

                if (employeeId <= 0)
                {
                    return Ok(response);
                }

                // Get ONLY this employee's FCM token
                var fcmToken =
                    await _notificationRepository
                        .GetEmployeeFCMToken(employeeId);

                if (!string.IsNullOrWhiteSpace(fcmToken))
                {
                    string title =
                        request.Status.Equals(
                            "Approved",
                            StringComparison.OrdinalIgnoreCase)
                            ? "Leave Approved"
                            : "Leave Rejected";

                    string message =
                        request.Status.Equals(
                            "Approved",
                            StringComparison.OrdinalIgnoreCase)
                            ? "Your leave application has been approved."
                            : "Your leave application has been rejected.";

                    await _firebaseNotificationService.SendNotification(
                        fcmToken,
                        title,
                        message);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("GetEmployeesBranchWise")]
        public async Task<IActionResult> GetEmployeesBranchWise([FromBody] GetEmployeesBranchWiseRequest request)
        {
            var response = await _employeeRepository.GetEmployeesBranchWise(request);
            return Ok(response);
        }

        [HttpPost("GetBranchesByCompany")]
        public async Task<IActionResult> GetBranchesByCompany([FromBody] GetBranchesByCompanyRequest request)
        {
            var response = await _employeeRepository.GetBranchesByCompany(request);
            return Ok(response);
        }

        [HttpPost("GetAttendanceDashboard")]
        public async Task<IActionResult> GetAttendanceDashboard([FromBody] GetAttendanceDashboardRequest request)
        {
            var response = await _employeeRepository.GetAttendanceDashboard(request);
            return Ok(response);
        }

        [HttpPost("AddEmployee")]
        public async Task<IActionResult> AddEmployee([FromBody] AddEmployeeRequest request)
        {
            var result = await _employeeRepository.AddEmployee(request);
            return Ok(result);
        }


        [HttpGet("GetAdminHRDetails")]
        public async Task<IActionResult> GetAdminHrDetails([FromQuery] int? userId)
        {
            var request = new GetAdminHRDetailsRequest
            {
                UserId = userId
            };

            var response = await _employeeRepository.GetAdminHRDetails(request);

            return Ok(response);
        }




        [HttpGet("GetDepartments")]
        public async Task<IActionResult> GetDepartments([FromQuery] GetDepartmentsRequest request)
        {
            var response = await _employeeRepository.GetDepartments(request);
            return Ok(response);
        }



        [HttpGet("GetDesignations")]
        public async Task<IActionResult> GetDesignations([FromQuery] GetDesignationsRequest request)
        {
            var response = await _employeeRepository.GetDesignations(request);
            return Ok(response);
        }



        [HttpGet("GetEmployeeLeaveApplications")]
        public async Task<IActionResult> GetEmployeeLeaveApplications(
        [FromQuery] int? employeeId = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50)
        {
            var request = new GetEmployeeLeaveApplicationsRequest
            {
                EmployeeId = employeeId,
                FromDate = fromDate,
                ToDate = toDate,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var response =
                await _adminHrRepository.GetEmployeeLeaveApplications(request);

            return Ok(response);
        }



        [HttpPost("UpdateOTPSettings")]
        public async Task<IActionResult> UpdateOTPSettings(
        [FromBody] UpdateOTPSettingsRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Request is required."
                });
            }

            if (request.OTPSettingId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "OTP Setting Id is required."
                });
            }

            if (request.OTPLength <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "OTP Length must be greater than 0."
                });
            }
            var response = await _adminHrRepository.UpdateOTPSettings(request);
            return Ok(response);
        }



        [HttpGet("GetEmployeeLogiOTPLengthList")]
        public async Task<IActionResult> GetEmployeeOTPList()
        {
            var response = await _adminHrRepository.GetEmployeeOTPList();

            return Ok(response);
        }



        [HttpPost("GetTodayEmployeesByStatus")]
        public async Task<IActionResult> GetTodayEmployeesByStatus(
        [FromBody] GetTodayEmployeesByStatusRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Status))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Status is required."
                });
            }

            var allowedStatuses = new[]
            {
            "OnLeave",
            "AbsentToday",
            "PresentToday",
            "AllEmployees"
            };

            if (!allowedStatuses.Contains(
                request.Status,
                StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message =
                        "Invalid status. Use OnLeave, AbsentToday or PresentToday."
                });
            }

            var response =
                await _adminHrRepository.GetTodayEmployeesByStatus(request);

            return Ok(response);
        }


        [HttpGet("GetEmployeesByBranchIds")]
        public async Task<IActionResult> GetEmployeesByBranchIds(
        [FromQuery] string branchIds)
        {
            if (string.IsNullOrWhiteSpace(branchIds))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "BranchIds are required."
                });
            }

            var request = new GetEmployeesByBranchIdsRequest
            {
                BranchIds = branchIds
            };

            var response =
                await _employeeRepository.GetEmployeesByBranchIds(request);

            return Ok(response);
        }


        [HttpPost("UpdateEmployeeUpdatePermission")]
        public async Task<IActionResult> UpdateEmployeeUpdatePermission(
        [FromBody] UpdateEmployeeUpdatePermissionRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Request is required."
                });
            }

            if (request.EmployeeId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "EmployeeId is required."
                });
            }

            var response =
                await _employeeRepository.UpdateEmployeeUpdatePermission(request);

            return Ok(response);
        }

        [HttpPost("InsertEmployeeSalaryStructure")]
        public async Task<IActionResult> InsertEmployeeSalaryStructure(
        [FromBody] InsertEmployeeSalaryStructureRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Request is required."
                });
            }

            if (request.EmployeeId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "EmployeeId is required."
                });
            }

            if (request.BasicSalary < 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Basic salary cannot be negative."
                });
            }

            if (request.EffectiveFrom == default)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "EffectiveFrom is required."
                });
            }

            var response =
                await _employeeRepository.InsertEmployeeSalaryStructure(request);

            return Ok(response);
        }

        [HttpGet("GetEmployeeSalaryStructure")]
        public async Task<IActionResult> GetEmployeeSalaryStructure(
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

            var response =
                await _employeeRepository.GetEmployeeSalaryStructure(employeeId);

            return Ok(response);
        }

        [HttpPost("GenerateMonthlySalary")]
        public async Task<IActionResult> GenerateMonthlySalary(
        [FromBody] GenerateMonthlySalaryRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Request is required."
                });
            }

            if (request.SalaryMonth.HasValue &&
                (request.SalaryMonth < 1 || request.SalaryMonth > 12))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "SalaryMonth must be between 1 and 12."
                });
            }

            if (request.SalaryYear.HasValue &&
                request.SalaryYear < 2000)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Invalid SalaryYear."
                });
            }

            var response =
                await _employeeRepository.GenerateMonthlySalary(request);

            return Ok(response);
        }



        [HttpGet("GetEmployeeSalaryMonthWise")]
        public async Task<IActionResult> GetEmployeeSalaryMonthWise(
        [FromQuery] GetEmployeeSalaryMonthWiseRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Request is required."
                });
            }

            if (request.SalaryMonth < 1 || request.SalaryMonth > 12)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "SalaryMonth must be between 1 and 12."
                });
            }

            if (request.SalaryYear < 2000)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Invalid SalaryYear."
                });
            }

            if (request.EmployeeId.HasValue &&
                request.EmployeeId.Value <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Invalid EmployeeId."
                });
            }

            var response =
                await _employeeRepository.GetEmployeeSalaryMonthWise(request);

            return Ok(response);
        }



        [HttpGet("GenerateSalarySlip")]
        public async Task<IActionResult> GenerateSalarySlip(
        [FromQuery] SalarySlipRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Request is required."
                });
            }

            if (request.EmployeeId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "EmployeeId is required."
                });
            }

            if (request.SalaryMonth < 1 ||
                request.SalaryMonth > 12)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "SalaryMonth must be between 1 and 12."
                });
            }

            if (request.SalaryYear < 2000)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Invalid SalaryYear."
                });
            }

            var html =
                await _employeeRepository.GenerateSalarySlip(request);

            if (string.IsNullOrWhiteSpace(html))
            {
                return NotFound(new
                {
                    Status = 0,
                    Message =
                        "Salary record not found for the selected employee and month."
                });
            }

            var pdf = await _htmlToPdfService.ConvertAsync(html);
            var fileName = $"SalarySlip_{request.EmployeeId}_{request.SalaryYear}_{request.SalaryMonth:D2}.pdf";

            return File(pdf, "application/pdf", fileName);
        }



        [HttpGet("DownloadEmployeeSalaryMonthWisePdf")]
        [HttpGet("DownloadSalarySlipPdf")]
        [HttpGet("DownloadEmployeeSalarySlipPdf")]
        public async Task<IActionResult> DownloadEmployeeSalaryMonthWisePdf(
        [FromQuery] GetEmployeeSalaryMonthWiseRequest request,
        [FromQuery] string? format = null)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Request is required."
                });
            }

            if (!request.EmployeeId.HasValue || request.EmployeeId.Value <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "EmployeeId is required."
                });
            }

            if (request.SalaryMonth < 1 || request.SalaryMonth > 12)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "SalaryMonth must be between 1 and 12."
                });
            }

            if (request.SalaryYear < 2000)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Invalid SalaryYear."
                });
            }

            var html = await _employeeRepository.GenerateEmployeeSalaryMonthWiseSlip(request);

            if (string.IsNullOrWhiteSpace(html))
            {
                return NotFound(new
                {
                    Status = 0,
                    Message = "Salary record not found for the selected employee, month, and year."
                });
            }

            if (string.Equals(format, "html", StringComparison.OrdinalIgnoreCase))
            {
                return Content(html, "text/html; charset=utf-8");
            }

            var pdf = await _htmlToPdfService.ConvertAsync(html);
            var fileName = $"PaySlip_{request.EmployeeId.Value}_{request.SalaryYear}_{request.SalaryMonth:D2}.pdf";

            return File(pdf, "application/pdf", fileName);
        }



        [HttpGet("GetAttendanceLogs")]
        public async Task<IActionResult> GetAttendanceLogs(
        [FromQuery] GetAttendanceLogsRequest request)
        {
            try
            {
                var result =
                    await _employeeRepository.GetAttendanceLogs(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        Status = 0,
                        Message = ex.Message
                    }
                );
            }
        }


        [HttpPost("DisableEmployeeByEmployeeId")]
        public async Task<IActionResult> DisableEmployee(
        [FromQuery] int employeeId,
        [FromQuery] int? modifiedBy)
        {
            try
            {
                var result = await _employeeRepository.DisableEmployee(
                    employeeId,
                    modifiedBy
                );

                return Ok(result);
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


        [HttpGet("DisableEmployeeByEmployeeId")]
        public async Task<IActionResult> DisableEmployees(
            [FromQuery] int employeeId,
            [FromQuery] int? modifiedBy)
        {
            try
            {
                var result = await _employeeRepository.DisableEmployee(
                    employeeId,
                    modifiedBy
                );

                return Ok(result);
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



        [HttpPost("EnableEmployeeByEmployeeId")]
        public async Task<IActionResult> EnableEmployeeByEmployeeId(
        [FromQuery] int employeeId,
        [FromQuery] int? modifiedBy)
        {
            try
            {
                var result = await _employeeRepository.EnableEmployee(
                    employeeId,
                    modifiedBy
                );

                return Ok(result);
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



        [HttpPost("get-all-work-from-home-requests")]
        public async Task<IActionResult> GetAllWorkFromHomeRequests(
        [FromBody] GetWorkFromHomeRequestsRequest request)
        {
            try
            {
                var result =
                    await _adminHrRepository.GetAllWorkFromHomeRequests(request);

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


        [HttpPost("approve-work-from-home")]
        public async Task<IActionResult> ApproveWorkFromHome(
        [FromBody] ApproveWorkFromHomeRequest request)
        {
            try
            {
                var result = await _adminHrRepository.ApproveWorkFromHome(request);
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


        [HttpPost("client-side-employee-allowed")]
        public async Task<IActionResult> CreateClientSideEmployeeAllowed(
        [FromBody] CreateClientSideEmployeeAllowedRequest request)
        {
            try
            {
                var result = await _adminHrRepository
                    .CreateClientSideEmployeeAllowed(request);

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


        [HttpGet("client-side-employees-allowed")]
        public async Task<IActionResult> GetClientSideEmployeesAllowed(
    [FromQuery] GetClientSideEmployeesAllowedRequest request)
        {
            try
            {
                var result = await _adminHrRepository
                    .GetClientSideEmployeesAllowed(request);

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

        [HttpPost("update-modify-allowed")]
        public async Task<IActionResult> UpdateEmployeeModifyAllowed(
        [FromBody] UpdateEmployeeModifyAllowedRequest request)
        {
            try
            {
                var result =
                    await _adminHrRepository.UpdateEmployeeModifyAllowed(request);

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



        [HttpPost("update-client-side-employee-allowed-to-date")]
        public async Task<IActionResult> UpdateClientSideEmployeeAllowedToDate(
        [FromBody] UpdateClientSideEmployeeAllowedToDateRequest request)
        {
            var response =
                await _employeeRepository
                    .UpdateClientSideEmployeeAllowedToDateAsync(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }


        [HttpGet("GetEmployeeBirthdays")]
        public async Task<IActionResult> GetEmployeeBirthdays(
            [FromQuery] GetEmployeeBirthdaysRequest request)
        {
            var response =
                await _adminHrRepository
                    .GetEmployeeBirthdaysAsync(request);

            if (response.Status == true)
                return Ok(response);

            return BadRequest(response);
        }


        [HttpGet("work-anniversaries")]
        public async Task<IActionResult> GetEmployeeWorkAnniversaries(
        [FromQuery] GetEmployeeWorkAnniversariesRequest request)
        {
            var response =
                await _employeeRepository
                    .GetEmployeeWorkAnniversariesAsync(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }



        [HttpPost("MarkLeaveApplicationAsRead")]
        public async Task<IActionResult> MarkLeaveApplicationAsRead(
            [FromBody] MarkLeaveApplicationReadRequest request)
        {
            try
            {
                if (request == null || request.LeaveApplicationId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Valid LeaveApplicationId is required."
                    });
                }
                var result =
                    await _adminHrRepository
                        .MarkLeaveApplicationAsReadAsync(
                            request.LeaveApplicationId
                        );

                return Ok(result);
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


        [HttpPost("MarkWorkFromHomeAsRead")]
        public async Task<IActionResult> MarkWorkFromHomeAsRead(
        [FromBody] MarkWorkFromHomeReadRequest request)
        {
            try
            {
                if (request == null || request.WorkFromHomeId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Valid WorkFromHomeId is required."
                    });
                }

                var result =
                    await _adminHrRepository
                        .MarkWorkFromHomeAsReadAsync(
                            request.WorkFromHomeId
                        );

                return Ok(result);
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

        [HttpGet("employee-salary-structure")]
        public async Task<IActionResult> GetEmployeeSalaryStructure(
        [FromQuery] GetEmployeeSalaryStructureRequest request)
        {
            var response =
                await _adminHrRepository.GetEmployeeSalaryStructure(request);
            if (response.Status == true)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpGet("recent-leave-applications")]
        public async Task<IActionResult> GetRecentLeaveApplications(
            [FromQuery] GetRecentLeaveApplicationsRequest request)
        {
            if (request.CompanyId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "CompanyId is required."
                });
            }

            if (request.BranchId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "BranchId is required."
                });
            }

            var response =
                await _adminHrRepository.GetRecentLeaveApplicationsAsync(request);

            if (response.Status == true)
                return Ok(response);

            return BadRequest(response);
        }




        [HttpPost("update")]
        public async Task<IActionResult> UpdateEmployeePermission(
    [FromBody] UpdateEmployeePermissionRequest request)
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

                if (request.PermissionId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Invalid PermissionId."
                    });
                }

                if (request.ModifiedBy <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "ModifiedBy is required."
                    });
                }

                if (request.FromDate == default)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "FromDate is required."
                    });
                }

                if (request.ToDate == default)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "ToDate is required."
                    });
                }

                if (request.ToDate < request.FromDate)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "ToDate cannot be earlier than FromDate."
                    });
                }

                if (string.IsNullOrWhiteSpace(request.HospitalName))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "HospitalName is required."
                    });
                }

                var response = await _repository.UpdateEmployeePermissionAsync(
                    request,
                    request.ModifiedBy
                );

                if (response == null)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "No response received."
                    });
                }

                if (response.Status == 1)
                    return Ok(response);

                return BadRequest(response);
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


        [HttpGet("GetEmployeesJoinedLast30Days")]
        public async Task<IActionResult> GetEmployeesJoinedLast30Days(
        [FromQuery] GetEmployeesJoinedLast30DaysRequest request)
        {
            var response = await _adminHrRepository.GetEmployeesJoinedLast30Days(request);
            return Ok(response);
        }

        [HttpGet("resignations")]
        public async Task<IActionResult> GetEmployeeResignations(
        [FromQuery] int companyId,
        [FromQuery] int branchId,
        [FromQuery] int? employeeId = null,
        [FromQuery] string? status = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
        {
            var request = new GetEmployeeResignationsRequest
            {
                CompanyId = companyId,
                BranchId = branchId,
                EmployeeId = employeeId,
                Status = status,
                FromDate = fromDate,
                ToDate = toDate
            };

            var response =
                await _employeeRepository
                    .GetEmployeeResignationsAsync(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }


        [HttpPost("approve-resignation")]
        public async Task<IActionResult> ApproveEmployeeResignation(
        [FromBody] ApproveEmployeeResignationRequest request)
        {
            var response = await _employeeRepository
                .ApproveEmployeeResignationAsync(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }


        [HttpGet("employee-status-summary")]
        public async Task<IActionResult> GetEmployeeStatusSummary(
        [FromQuery] int companyId,
        [FromQuery] int branchId,
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate)
        {
            var request = new GetEmployeeStatusSummaryRequest
            {
                CompanyId = companyId,
                BranchId = branchId,
                FromDate = fromDate,
                ToDate = toDate
            };

            var response = await _employeeRepository
                .GetEmployeeStatusSummaryAsync(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }


        [HttpPost("generate-monthly-payroll")]
        public async Task<IActionResult> GenerateMonthlyPayroll(
        [FromBody] GenerateMonthlyPayrollRequest request)
        {
            var response = await _employeeRepository.GenerateMonthlyPayrollAsync(request);
            if (response.Status == 1)
                return Ok(response);
            return BadRequest(response);
        }

        [HttpGet("salary-distribution-ctc")]
        public async Task<IActionResult> GetSalaryDistributionCTC(
    [FromQuery] int companyId,
    [FromQuery] int branchId)
        {
            try
            {
                if (companyId <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "CompanyId is required.",
                        Data = null
                    });
                }

                if (branchId <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "BranchId is required.",
                        Data = null
                    });
                }
                var result = await _adminHrRepository
                    .GetSalaryDistributionCTCAsync(companyId, branchId);
                return Ok(new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Salary distribution fetched successfully.",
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


        [HttpGet("leave-summary")]
        public async Task<IActionResult> GetLeaveSummary(
        [FromQuery] int companyId,
        [FromQuery] int branchId,
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate)
        {
            try
            {
                if (companyId <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "CompanyId is required.",
                        Data = null
                    });
                }

                if (branchId <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "BranchId is required.",
                        Data = null
                    });
                }

                if (fromDate > toDate)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "FromDate cannot be greater than ToDate.",
                        Data = null
                    });
                }

                var result = await _adminHrRepository.GetLeaveSummaryAsync(
                    companyId,
                    branchId,
                    fromDate,
                    toDate
                );

                return Ok(new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Leave summary fetched successfully.",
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


        [HttpGet("top-earners")]
        public async Task<IActionResult> GetTopEarnersWithoutLeave(
        [FromQuery] int companyId,
        [FromQuery] int branchId,
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate)
        {
            try
            {
                if (companyId <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "CompanyId is required.",
                        Data = null
                    });
                }

                if (branchId <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "BranchId is required.",
                        Data = null
                    });
                }

                if (fromDate > toDate)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "FromDate cannot be greater than ToDate.",
                        Data = null
                    });
                }

                var result = await _adminHrRepository
                    .GetTopEarnersWithoutLeaveAsync(
                        companyId,
                        branchId,
                        fromDate,
                        toDate
                    );

                return Ok(new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Top earners without leave fetched successfully.",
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

        [HttpGet("unread-resignations")]
        public async Task<IActionResult> GetUnreadEmployeeResignations(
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

                var result = await _adminHrRepository
                    .GetUnreadEmployeeResignationsAsync(
                        companyId,
                        branchId
                    );

                return Ok(new
                {
                    status = 1,
                    message = "Unread employee resignations fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = ex.Message
                });
            }
        }


        [HttpPost("mark-resignation-as-read/{resignationId}")]
        public async Task<IActionResult> MarkEmployeeResignationAsRead(
        [FromRoute] int resignationId)
        {
            try
            {
                if (resignationId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Valid ResignationId is required."
                    });
                }
                var result = await _adminHrRepository
                    .MarkEmployeeResignationAsReadAsync(resignationId);

                if (result == null)
                {
                    return NotFound(new
                    {
                        status = 0,
                        message = "Resignation not found."
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = ex.Message
                });
            }
        }


        [HttpGet("employees-by-departmentId")]
        public async Task<IActionResult> GetEmployeesByDepartment(
            [FromQuery] int departmentId)
        {
            try
            {
                if (departmentId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Valid DepartmentId is required."
                    });
                }
                var result = await _adminHrRepository.GetEmployeesByDepartmentIdAsync(departmentId);
                return Ok(new
                {
                    status = 1,
                    message = "Employees fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = ex.Message
                });
            }
        }


        [HttpPost("mark-attendance")]
        public async Task<IActionResult> MarkEmployeeAttendance(
            [FromBody] MarkEmployeeAttendanceRequest request)
        {
            try
            {
                if (request.EmployeeId <= 0 ||
                    request.CompanyId <= 0 ||
                    request.BranchId <= 0 ||
                    request.CreatedBy <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "EmployeeId, CompanyId, BranchId and CreatedBy are required.",
                        Data = null
                    });
                }

                var result = await _adminHrRepository.MarkEmployeeAttendance(request);

                if (result == null)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Unable to mark attendance.",
                        Data = null
                    });
                }

                return Ok(new ApiResponse<dynamic>
                {
                    Status = result.Status,
                    Message = result.Message,
                    Data = result
                });
            }
            catch (SqlException ex)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "An error occurred while marking attendance.",
                    Data = null
                });
            }
        }


        [HttpPost("save-update-leave")]
        public async Task<IActionResult> SaveLeaveType(
            [FromBody] SaveLeaveTypeRequest request)
        {
            try
            {
                var result = await _adminHrRepository.SaveLeaveTypeAsync(request);

                if (result == null)
                {
                    return Ok(new
                    {
                        status = 0,
                        message = "No response returned from database."
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = ex.Message
                });
            }
        }

        [HttpGet("GetEmployeeOvertime")]
        public async Task<IActionResult> GetEmployeeOvertime(
            [FromQuery] GetEmployeeOvertimeRequest request)
        {
            var response = await _adminHrRepository.GetEmployeeOvertime(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }


        [HttpGet("GetEmployeeOvertimeSettings")]
        public async Task<IActionResult> GetEmployeeOvertimeSettings()
        {
            var response = await _adminHrRepository.GetEmployeeOvertimeSettings();

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }


        [HttpPost("SaveUpadteEmployeeOvertimeSettings")]
        public async Task<IActionResult> SaveEmployeeOvertimeSettings(
            [FromBody] EmployeeOvertimeSettingsRequest request)
        {
            var response = await _adminHrRepository
                .SaveEmployeeOvertimeSettings(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpPost("UpdateAttendanceOTApproval")]
        public async Task<IActionResult> UpdateAttendanceOTApproval(
            [FromBody] UpdateAttendanceOTApprovalRequest request)
        {
            if (request.AttendanceId <= 0)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Valid AttendanceId is required.",
                    Data = null
                });
            }

            if (string.IsNullOrWhiteSpace(request.OTApproved))
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "OTApproved is required.",
                    Data = null
                });
            }

            var response = await _adminHrRepository.UpdateAttendanceOTApproval(request);

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }

        [HttpGet("GetMonthlyOTTrend")]
        public async Task<IActionResult> GetMonthlyOTTrend(
            [FromQuery] int months = 6,
            [FromQuery] int? employeeId = null)
        {
            var response = await _adminHrRepository.GetMonthlyOTTrend(
                months,
                employeeId
            );

            if (response.Status == 1)
                return Ok(response);

            return BadRequest(response);
        }


        [HttpPost("save/update-advance-request")]
        public async Task<IActionResult> SaveEmployeeAdvanceRequest(
            [FromBody] EmployeeAdvanceRequestModel model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Invalid request."
                    });
                }

                if (model.EmployeeId <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "EmployeeId is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(model.AdvanceType))
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "AdvanceType is required."
                    });
                }

                if (model.RequestedAmount <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Requested amount must be greater than zero."
                    });
                }

                if (model.NumberOfInstallments <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Number of installments must be greater than zero."
                    });
                }

                var result =
                    await _adminHrRepository.SaveEmployeeAdvanceRequest(model);

                if (result == null)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Unable to save advance request."
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message
                });
            }
        }


        [HttpGet("get-advance-requests")]
        public async Task<IActionResult> GetEmployeeAdvanceRequests(
            [FromQuery] int? employeeId = null,
            [FromQuery] int? departmentId = null,
            [FromQuery] string? status = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result =
                    await _adminHrRepository.GetEmployeeAdvanceRequests(
                        employeeId,
                        departmentId,
                        status,
                        fromDate,
                        toDate
                    );

                return Ok(new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Advance requests retrieved successfully.",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("update-advance-status")]
        public async Task<IActionResult> UpdateEmployeeAdvanceStatus(
            [FromBody] EmployeeAdvanceStatusModel model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Invalid request."
                    });
                }

                if (model.AdvanceRequestId <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "AdvanceRequestId is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(model.Status))
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Status is required."
                    });
                }

                var result =
                    await _adminHrRepository.UpdateEmployeeAdvanceStatus(model);

                if (result == null)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Unable to update advance status."
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message
                });
            }
        }


        [HttpPost("UpdateEmployeeShift")]
        public async Task<IActionResult> UpdateEmployeeShift(
        [FromBody] UpdateEmployeeShiftRequest request)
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

            // Validate EmployeeIds
            if (string.IsNullOrWhiteSpace(request.EmployeeIds))
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Please provide EmployeeIds.",
                    Data = null
                });
            }

            var validEmployeeIds = request.EmployeeIds
                .Split(',')
                .All(id => int.TryParse(id.Trim(), out var value) && value > 0);

            if (!validEmployeeIds)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Invalid EmployeeIds. Provide comma-separated positive integer IDs.",
                    Data = null
                });
            }

            if (request.ShiftId <= 0)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Please provide a valid ShiftId.",
                    Data = null
                });
            }

            if (request.ModifiedBy <= 0)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Please provide a valid ModifiedBy.",
                    Data = null
                });
            }

            var response = await _adminHrRepository.UpdateEmployeeShift(request);

            return response.Status == 1
                ? Ok(response)
                : BadRequest(response);
        }

        [HttpPost("HRApproval")]
        public async Task<IActionResult> HRApproval(
        [FromBody] HRLeaveApprovalRequest request)
        {
            var response = await _adminHrRepository.HRApproveRejectLeave(request);

            return Ok(response);
        }


        [HttpPost("update-users-role")]
        public async Task<IActionResult> UpdateUsersRole(
            [FromBody] UpdateUsersRoleRequest request)
        {
            var response = await _adminHrRepository.UpdateUsersRole(request);

            return Ok(response);
        }


    }
}
