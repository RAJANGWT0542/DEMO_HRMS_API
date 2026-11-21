using System.Text.Json;
using HRManagement.API.AI.Authorization;
using HRManagement.API.AI.Models;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.AdminHR;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Employee;
using HRManagement.API.Models.Leave;

namespace HRManagement.API.AI.Tools
{
    public class HrmsWorkArrangementTools
    {
        private readonly IAdminHRRepository _adminHrRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly HrmsAuthorizationService _authService;

        public HrmsWorkArrangementTools(
            IAdminHRRepository adminHrRepository,
            IEmployeeRepository employeeRepository,
            HrmsAuthorizationService authService)
        {
            _adminHrRepository = adminHrRepository;
            _employeeRepository = employeeRepository;
            _authService = authService;
        }

        public List<ToolDefinition> GetTools()
        {
            return new List<ToolDefinition>
            {
                new ToolDefinition
                {
                    Name = "get_client_side_employees",
                    Description = "Retrieve employees assigned to work at client sites or hospitals (e.g. Sudha Medical, Care Hospital), their client names, assigned date ranges (FromDate to ToDate), and active/expired status.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Filter by Employee ID (Admin only; defaults to all)" },
                            hospitalId = new { type = "integer", description = "Filter by Client / Hospital ID (optional)" },
                            fromDate = new { type = "string", description = "Start of assignment date range in YYYY-MM-DD format (optional)" },
                            toDate = new { type = "string", description = "End of assignment date range in YYYY-MM-DD format (optional)" },
                            isAllowed = new { type = "boolean", description = "Filter by active permission status (true = active, false = inactive/expired)" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int? targetId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : (int?)null;
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            targetId = context.IntEmployeeId;
                        }

                        int? hospitalId = input.TryGetProperty("hospitalId", out var hProp) && hProp.TryGetInt32(out var hVal) ? hVal : (int?)null;
                        bool? isAllowed = input.TryGetProperty("isAllowed", out var aProp) && aProp.ValueKind != JsonValueKind.Null ? aProp.GetBoolean() : (bool?)null;
                        DateTime? fromDate = input.TryGetProperty("fromDate", out var fProp) && DateTime.TryParse(fProp.GetString(), out var fVal) ? fVal : (DateTime?)null;
                        DateTime? toDate = input.TryGetProperty("toDate", out var tProp) && DateTime.TryParse(tProp.GetString(), out var tVal) ? tVal : (DateTime?)null;

                        var req = new GetClientSideEmployeesAllowedRequest
                        {
                            EmployeeId = targetId,
                            HospitalId = hospitalId,
                            IsAllowed = isAllowed,
                            FromDate = fromDate,
                            ToDate = toDate
                        };

                        var res = await _adminHrRepository.GetClientSideEmployeesAllowed(req);
                        return res;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_wfh_applications",
                    Description = "Retrieve Work From Home (WFH) applications, date ranges, reasons, and approval status.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Filter by Employee ID (Admin only; defaults to all)" },
                            appliedFromDate = new { type = "string", description = "Start of applied date in YYYY-MM-DD format (optional)" },
                            appliedToDate = new { type = "string", description = "End of applied date in YYYY-MM-DD format (optional)" },
                            isApproved = new { type = "boolean", description = "Filter by approval status (true = approved, false = pending/rejected)" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int? targetId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : (int?)null;
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            targetId = context.IntEmployeeId;
                        }

                        DateTime? fromDate = input.TryGetProperty("appliedFromDate", out var fProp) && DateTime.TryParse(fProp.GetString(), out var fVal) ? fVal : (DateTime?)null;
                        DateTime? toDate = input.TryGetProperty("appliedToDate", out var tProp) && DateTime.TryParse(tProp.GetString(), out var tVal) ? tVal : (DateTime?)null;
                        bool? isApproved = input.TryGetProperty("isApproved", out var aProp) && aProp.ValueKind != JsonValueKind.Null ? aProp.GetBoolean() : (bool?)null;

                        var req = new GetWorkFromHomeRequestsRequest
                        {
                            EmployeeId = targetId,
                            AppliedFromDate = fromDate,
                            AppliedToDate = toDate,
                            IsApproved = isApproved
                        };

                        var res = await _adminHrRepository.GetAllWorkFromHomeRequests(req);
                        return res;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_today_employees_by_status",
                    Description = "Get company-wide employee lists categorized by today's attendance status: 'PresentToday' (checked in), 'AbsentToday' (not checked in), 'OnLeave' (on approved leave today), or 'AllEmployees'. Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "status" },
                        properties = new
                        {
                            status = new { type = "string", description = "Required. Allowed values: 'PresentToday', 'AbsentToday', 'OnLeave', 'AllEmployees'" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can view company-wide status lists." };
                        }

                        string status = input.TryGetProperty("status", out var sProp) ? sProp.GetString() ?? "AllEmployees" : "AllEmployees";

                        // Map common phrases
                        if (status.Contains("leave", StringComparison.OrdinalIgnoreCase)) status = "OnLeave";
                        else if (status.Contains("present", StringComparison.OrdinalIgnoreCase)) status = "PresentToday";
                        else if (status.Contains("absent", StringComparison.OrdinalIgnoreCase)) status = "AbsentToday";

                        var req = new GetTodayEmployeesByStatusRequest { Status = status };
                        var res = await _adminHrRepository.GetTodayEmployeesByStatus(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_all_leave_applications",
                    Description = "Retrieve company-wide leave applications across all employees with date range (fromDate, toDate), status ('Pending', 'Approved', 'Rejected'), or employeeId. Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Target employee ID (optional)" },
                            fromDate = new { type = "string", description = "Start date in YYYY-MM-DD format (optional)" },
                            toDate = new { type = "string", description = "End date in YYYY-MM-DD format (optional)" },
                            pageNumber = new { type = "integer", description = "Page number (default: 1)" },
                            pageSize = new { type = "integer", description = "Page size (default: 50)" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can view company-wide leave applications." };
                        }

                        int? targetId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : (int?)null;
                        DateTime? fromDate = input.TryGetProperty("fromDate", out var fProp) && DateTime.TryParse(fProp.GetString(), out var fVal) ? fVal : (DateTime?)null;
                        DateTime? toDate = input.TryGetProperty("toDate", out var tProp) && DateTime.TryParse(tProp.GetString(), out var tVal) ? tVal : (DateTime?)null;
                        int pageNumber = input.TryGetProperty("pageNumber", out var pProp) && pProp.TryGetInt32(out var pVal) ? pVal : 1;
                        int pageSize = input.TryGetProperty("pageSize", out var psProp) && psProp.TryGetInt32(out var psVal) ? psVal : 50;

                        var req = new GetEmployeeLeaveApplicationsRequest
                        {
                            EmployeeId = targetId,
                            FromDate = fromDate,
                            ToDate = toDate,
                            PageNumber = pageNumber,
                            PageSize = pageSize
                        };

                        var res = await _adminHrRepository.GetEmployeeLeaveApplications(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_company_payroll_overview",
                    Description = "Get organization-wide salary distribution and CTC expense breakdown across branches and departments. Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            companyId = new { type = "integer", description = "Company ID (default: 5)" },
                            branchId = new { type = "integer", description = "Branch ID (default: 1)" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can view company-wide payroll distribution." };
                        }

                        int companyId = input.TryGetProperty("companyId", out var cProp) && cProp.TryGetInt32(out var cVal) ? cVal : 5;
                        int branchId = input.TryGetProperty("branchId", out var bProp) && bProp.TryGetInt32(out var bVal) ? bVal : 1;

                        var res = await _adminHrRepository.GetSalaryDistributionCTCAsync(companyId, branchId);
                        return res;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_employee_advance_requests",
                    Description = "Get employee salary advance requests, emergency advance amounts, dates, reasons, and approval status. Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Filter by Employee ID (optional)" },
                            departmentId = new { type = "integer", description = "Filter by Department ID (optional)" },
                            status = new { type = "string", description = "Filter by status: 'Pending', 'Approved', 'Rejected' (optional)" },
                            fromDate = new { type = "string", description = "Start date (YYYY-MM-DD)" },
                            toDate = new { type = "string", description = "End date (YYYY-MM-DD)" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can view advance requests." };
                        }

                        int? empId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : (int?)null;
                        int? deptId = input.TryGetProperty("departmentId", out var dProp) && dProp.TryGetInt32(out var dVal) ? dVal : (int?)null;
                        string? status = input.TryGetProperty("status", out var sProp) ? sProp.GetString() : null;
                        DateTime? fromDate = input.TryGetProperty("fromDate", out var fProp) && DateTime.TryParse(fProp.GetString(), out var fVal) ? fVal : (DateTime?)null;
                        DateTime? toDate = input.TryGetProperty("toDate", out var tProp) && DateTime.TryParse(tProp.GetString(), out var tVal) ? tVal : (DateTime?)null;

                        var res = await _adminHrRepository.GetEmployeeAdvanceRequests(empId, deptId, status, fromDate, toDate);
                        return res;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_employee_allow_permissions",
                    Description = "Fetch the current 'Allow Permission' status for an employee (Address, Bank, Document, Personal Information update permissions, and Selfie Attendance permission). Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "employeeId" },
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Target Employee ID" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can view employee update permissions." };
                        }

                        int employeeId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : context.IntEmployeeId;

                        var updatePerms = await _employeeRepository.GetEmployeeUpdatePermissions(new GetEmployeeUpdatePermissionsRequest { EmployeeId = employeeId });
                        var selfiePerm = await _employeeRepository.GetEmployeeAllowSelfie(employeeId);

                        return new
                        {
                            employeeId = employeeId,
                            updatePermissions = updatePerms,
                            selfieAttendance = selfiePerm
                        };
                    }
                },
                new ToolDefinition
                {
                    Name = "enable_all_employee_permissions",
                    Description = "Enable ALL update and attendance permissions for an employee at once: Personal Information update, Address update, Bank details update, Document update, and Selfie Attendance permission. Use when user says 'enable all permission', 'give permission to <name>', or 'allow permissions'. Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "employeeId" },
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Target Employee ID" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can grant employee permissions." };
                        }

                        int employeeId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : 0;
                        if (employeeId <= 0)
                        {
                            return new { error = "Valid EmployeeId is required to enable permissions." };
                        }

                        // 1. Personal Information Update (SP_UpdateEmployeeModifyAllowed)
                        await _adminHrRepository.UpdateEmployeeModifyAllowed(new UpdateEmployeeModifyAllowedRequest
                        {
                            EmployeeId = employeeId,
                            ModifyAllowed = true
                        });

                        // 2. Address Details Update (SP_UpdateEmployeeUpdatePermission, type: 0)
                        await _employeeRepository.UpdateEmployeeUpdatePermission(new UpdateEmployeeUpdatePermissionRequest
                        {
                            EmployeeId = employeeId,
                            Type = EmployeeUpdatePermissionType.Address,
                            IsEmployeeUpdateAllowed = true
                        });

                        // 3. Bank Details Update (type: 1)
                        await _employeeRepository.UpdateEmployeeUpdatePermission(new UpdateEmployeeUpdatePermissionRequest
                        {
                            EmployeeId = employeeId,
                            Type = EmployeeUpdatePermissionType.Bank,
                            IsEmployeeUpdateAllowed = true
                        });

                        // 4. Document Details Update (type: 2)
                        await _employeeRepository.UpdateEmployeeUpdatePermission(new UpdateEmployeeUpdatePermissionRequest
                        {
                            EmployeeId = employeeId,
                            Type = EmployeeUpdatePermissionType.Document,
                            IsEmployeeUpdateAllowed = true
                        });

                        // 5. Selfie Attendance (SP_UpdateEmployeeAllowSelfie)
                        await _employeeRepository.UpdateEmployeeAllowSelfie(new UpdateEmployeeAllowSelfieRequest
                        {
                            EmployeeIds = employeeId.ToString(),
                            AllowSelfie = true
                        });

                        return new
                        {
                            status = 1,
                            message = $"All permissions successfully granted and enabled for Employee ID {employeeId}.",
                            permissionsEnabled = new
                            {
                                personalInformationUpdate = true,
                                addressUpdate = true,
                                bankDetailsUpdate = true,
                                documentUpdate = true,
                                allowSelfieAttendance = true
                            }
                        };
                    }
                },
                new ToolDefinition
                {
                    Name = "update_employee_allow_permission",
                    Description = "Update a specific permission for an employee: 'PersonalInformation', 'Address', 'Bank', 'Document', or 'Selfie'. Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "employeeId", "permissionType" },
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Target Employee ID" },
                            permissionType = new { type = "string", description = "Permission to update: 'PersonalInformation', 'Address', 'Bank', 'Document', or 'Selfie'" },
                            isAllowed = new { type = "boolean", description = "Whether the permission is allowed (default: true)" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can modify permissions." };
                        }

                        int employeeId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : 0;
                        string pType = input.TryGetProperty("permissionType", out var ptProp) ? ptProp.GetString()?.Trim().ToLowerInvariant() ?? "" : "";
                        bool isAllowed = !input.TryGetProperty("isAllowed", out var aProp) || aProp.ValueKind == JsonValueKind.Null || aProp.GetBoolean();

                        if (employeeId <= 0)
                        {
                            return new { error = "Valid EmployeeId is required." };
                        }

                        if (pType.Contains("person"))
                        {
                            var res = await _adminHrRepository.UpdateEmployeeModifyAllowed(new UpdateEmployeeModifyAllowedRequest
                            {
                                EmployeeId = employeeId,
                                ModifyAllowed = isAllowed
                            });
                            return new { status = 1, message = $"Personal Information update permission set to {isAllowed} for Employee {employeeId}.", result = res };
                        }
                        else if (pType.Contains("address"))
                        {
                            var res = await _employeeRepository.UpdateEmployeeUpdatePermission(new UpdateEmployeeUpdatePermissionRequest
                            {
                                EmployeeId = employeeId,
                                Type = EmployeeUpdatePermissionType.Address,
                                IsEmployeeUpdateAllowed = isAllowed
                            });
                            return new { status = 1, message = $"Address update permission set to {isAllowed} for Employee {employeeId}.", result = res };
                        }
                        else if (pType.Contains("bank"))
                        {
                            var res = await _employeeRepository.UpdateEmployeeUpdatePermission(new UpdateEmployeeUpdatePermissionRequest
                            {
                                EmployeeId = employeeId,
                                Type = EmployeeUpdatePermissionType.Bank,
                                IsEmployeeUpdateAllowed = isAllowed
                            });
                            return new { status = 1, message = $"Bank details update permission set to {isAllowed} for Employee {employeeId}.", result = res };
                        }
                        else if (pType.Contains("doc"))
                        {
                            var res = await _employeeRepository.UpdateEmployeeUpdatePermission(new UpdateEmployeeUpdatePermissionRequest
                            {
                                EmployeeId = employeeId,
                                Type = EmployeeUpdatePermissionType.Document,
                                IsEmployeeUpdateAllowed = isAllowed
                            });
                            return new { status = 1, message = $"Document update permission set to {isAllowed} for Employee {employeeId}.", result = res };
                        }
                        else if (pType.Contains("selfie"))
                        {
                            var res = await _employeeRepository.UpdateEmployeeAllowSelfie(new UpdateEmployeeAllowSelfieRequest
                            {
                                EmployeeIds = employeeId.ToString(),
                                AllowSelfie = isAllowed
                            });
                            return new { status = 1, message = $"Selfie attendance permission set to {isAllowed} for Employee {employeeId}.", result = res };
                        }
                        else
                        {
                            return new { error = $"Unknown permissionType '{pType}'. Allowed: 'PersonalInformation', 'Address', 'Bank', 'Document', 'Selfie'." };
                        }
                    }
                },
                new ToolDefinition
                {
                    Name = "create_client_side_permission",
                    Description = "Assign or grant client-side / onsite hospital service permission for an employee (e.g. Sudha Medical, Care Hospital). Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "employeeId", "hospitalName" },
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Target Employee ID" },
                            hospitalName = new { type = "string", description = "Name of the client site or hospital (e.g. 'SUDHA MEDICAL COLLEGE , KOTA')" },
                            fromDate = new { type = "string", description = "Start date in YYYY-MM-DD format (default: today)" },
                            toDate = new { type = "string", description = "End date in YYYY-MM-DD format (default: end of current month)" },
                            reason = new { type = "string", description = "Reason for client site assignment (e.g. 'Implementation & Training')" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can assign client side permissions." };
                        }

                        int employeeId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : 0;
                        string hospitalName = input.TryGetProperty("hospitalName", out var hProp) ? hProp.GetString() ?? "" : "";
                        string reason = input.TryGetProperty("reason", out var rProp) ? rProp.GetString() ?? "Implementation & Client Deployment" : "Implementation & Client Deployment";

                        var now = DateTime.Now;
                        DateTime fromDate = now.Date;
                        DateTime toDate = new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));

                        if (input.TryGetProperty("fromDate", out var fProp) && DateTime.TryParse(fProp.GetString(), out var fVal))
                            fromDate = fVal;
                        if (input.TryGetProperty("toDate", out var tProp) && DateTime.TryParse(tProp.GetString(), out var tVal))
                            toDate = tVal;

                        var req = new CreateClientSideEmployeeAllowedRequest
                        {
                            EmployeeId = employeeId,
                            HospitalName = hospitalName,
                            FromDate = fromDate,
                            ToDate = toDate,
                            IsAllowed = true,
                            IsActive = true,
                            Reason = reason,
                            CreatedBy = context.UserId
                        };

                        var res = await _adminHrRepository.CreateClientSideEmployeeAllowed(req);
                        return res;
                    }
                },
                new ToolDefinition
                {
                    Name = "approve_wfh_application",
                    Description = "Approve or reject a Work From Home (WFH) application. Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "workFromHomeId", "actionType" },
                        properties = new
                        {
                            workFromHomeId = new { type = "integer", description = "WFH application ID" },
                            actionType = new { type = "integer", description = "1 = Approve, 2 = Reject" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can approve or reject WFH applications." };
                        }

                        int wfhId = input.TryGetProperty("workFromHomeId", out var wProp) && wProp.TryGetInt32(out var wVal) ? wVal : 0;
                        int action = input.TryGetProperty("actionType", out var aProp) && aProp.TryGetInt32(out var aVal) ? aVal : 1;

                        var req = new ApproveWorkFromHomeRequest
                        {
                            WorkFromHomeId = wfhId,
                            ApprovedBy = context.UserId,
                            ActionType = action
                        };

                        var res = await _adminHrRepository.ApproveWorkFromHome(req);
                        return res;
                    }
                },
                new ToolDefinition
                {
                    Name = "apply_work_from_home",
                    Description = "Apply for Work From Home (WFH) on behalf of an employee or current user. IMPORTANT: Work From Home is NOT a leave. NEVER call apply_for_leave when the user asks for Work From Home. You MUST use apply_work_from_home.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "fromDate", "toDate", "reason" },
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Employee ID to apply WFH for (Admin only; defaults to current logged-in employee)" },
                            fromDate = new { type = "string", description = "Start date for Work From Home in YYYY-MM-DD format" },
                            toDate = new { type = "string", description = "End date for Work From Home in YYYY-MM-DD format" },
                            reason = new { type = "string", description = "Reason for requesting Work From Home" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int targetId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal)
                            ? idVal
                            : context.IntEmployeeId;

                        if (!_authService.CanViewAllEmployees(context))
                        {
                            targetId = context.IntEmployeeId;
                        }

                        DateTime fromDate = DateTime.Parse(input.GetProperty("fromDate").GetString()!);
                        DateTime toDate = DateTime.Parse(input.GetProperty("toDate").GetString()!);
                        string reason = input.TryGetProperty("reason", out var rProp) ? rProp.GetString() ?? "Work from home" : "Work from home";

                        var req = new global::ApplyWorkFromHomeRequest
                        {
                            EmployeeId = targetId,
                            FromDate = fromDate,
                            ToDate = toDate,
                            Reason = reason,
                            CreatedBy = context.IntEmployeeId
                        };

                        var res = await _employeeRepository.ApplyWorkFromHome(req);
                        return res;
                    }
                }
            };
        }
    }
}
