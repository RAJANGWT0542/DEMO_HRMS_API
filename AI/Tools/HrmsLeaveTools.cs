using System.Text.Json;
using HRManagement.API.AI.Authorization;
using HRManagement.API.AI.Models;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Leave;

namespace HRManagement.API.AI.Tools
{
    public class HrmsLeaveTools
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly HrmsAuthorizationService _authService;

        public HrmsLeaveTools(IEmployeeRepository employeeRepository, HrmsAuthorizationService authService)
        {
            _employeeRepository = employeeRepository;
            _authService = authService;
        }

        public List<ToolDefinition> GetTools()
        {
            return new List<ToolDefinition>
            {
                new ToolDefinition
                {
                    Name = "get_applied_leaves",
                    Description = "Get applied leave requests and their status (Pending, Approved, Rejected). Employees can only view their own leaves.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Employee ID (Admin only; defaults to current user)" },
                            status = new { type = "string", description = "Filter by status: 'Pending', 'Approved', 'Rejected'" },
                            fromDate = new { type = "string", description = "Start date (YYYY-MM-DD)" },
                            toDate = new { type = "string", description = "End date (YYYY-MM-DD)" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int targetId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : context.IntEmployeeId;
                        int effectiveId = _authService.GetEffectiveEmployeeId(context, targetId);

                        string? status = input.TryGetProperty("status", out var sProp) ? sProp.GetString() : null;
                        DateTime? fromDate = input.TryGetProperty("fromDate", out var fProp) && DateTime.TryParse(fProp.GetString(), out var fVal) ? fVal : null;
                        DateTime? toDate = input.TryGetProperty("toDate", out var tProp) && DateTime.TryParse(tProp.GetString(), out var tVal) ? tVal : null;

                        var req = new GetAppliedLeaveRequest
                        {
                            EmployeeId = effectiveId,
                            Status = status,
                            FromDate = fromDate,
                            ToDate = toDate
                        };

                        var res = await _employeeRepository.GetAppliedLeaves(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "apply_for_leave",
                    Description = "Apply for official leave (Casual Leave, Sick Leave, Earned Leave) on behalf of the current logged-in employee. IMPORTANT: DO NOT USE FOR WORK FROM HOME (WFH). Work From Home is NOT a leave. If the user asks for Work From Home (WFH), you MUST call apply_work_from_home instead.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "leaveTypeId", "fromDate", "toDate", "reason" },
                        properties = new
                        {
                            leaveTypeId = new { type = "integer", description = "Leave Type ID (1: Casual Leave, 2: Sick Leave, 3: Earned Leave, etc.)" },
                            fromDate = new { type = "string", description = "Start date (YYYY-MM-DD)" },
                            toDate = new { type = "string", description = "End date (YYYY-MM-DD)" },
                            reason = new { type = "string", description = "Detailed reason for taking leave" },
                            isHalfDay = new { type = "boolean", description = "Whether it is a half day leave" },
                            halfDaySession = new { type = "string", description = "If half day: 'First Half' or 'Second Half'" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int leaveTypeId = input.GetProperty("leaveTypeId").GetInt32();
                        DateTime fromDate = DateTime.Parse(input.GetProperty("fromDate").GetString()!);
                        DateTime toDate = DateTime.Parse(input.GetProperty("toDate").GetString()!);
                        string reason = input.GetProperty("reason").GetString()!;
                        bool isHalfDay = input.TryGetProperty("isHalfDay", out var hProp) && hProp.GetBoolean();
                        string? halfDaySession = input.TryGetProperty("halfDaySession", out var sProp) ? sProp.GetString() : null;

                        var req = new ApplyLeaveRequest
                        {
                            EmployeeId = context.IntEmployeeId,
                            LeaveTypeId = leaveTypeId,
                            FromDate = fromDate,
                            ToDate = toDate,
                            Reason = reason,
                            IsHalfDay = isHalfDay,
                            HalfDaySession = halfDaySession
                        };

                        var res = await _employeeRepository.ApplyEmployeeLeave(req);
                        return new
                        {
                            success = res.Status == 1,
                            message = res.Message,
                            data = res.Data
                        };
                    }
                },
                new ToolDefinition
                {
                    Name = "approve_or_reject_leave",
                    Description = "Approve or reject an employee's leave request. Restricted to Admin and Super Admin roles only.",
                    RequiresConfirmation = true,
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "leaveApplicationId", "status", "approvalRemarks" },
                        properties = new
                        {
                            leaveApplicationId = new { type = "integer", description = "ID of the leave application" },
                            status = new { type = "string", description = "'Approved' or 'Rejected'" },
                            approvalRemarks = new { type = "string", description = "Remarks explaining the decision" }
                        }
                    },
                    CanExecute = context => _authService.CanApproveRejectLeave(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanApproveRejectLeave(context))
                        {
                            return new { error = "Access Denied: Only Admins can approve or reject leaves." };
                        }

                        int leaveAppId = input.GetProperty("leaveApplicationId").GetInt32();
                        string status = input.GetProperty("status").GetString()!;
                        string remarks = input.GetProperty("approvalRemarks").GetString()!;

                        var req = new ApproveRejectLeaveRequest
                        {
                            LeaveApplicationId = leaveAppId,
                            Status = status,
                            ApprovalRemarks = remarks,
                            ActionBy = context.UserId
                        };

                        var res = await _employeeRepository.ApproveRejectLeave(req);
                        return new
                        {
                            success = res.Status == 1,
                            message = res.Message,
                            data = res.Data
                        };
                    }
                }
            };
        }
    }
}
