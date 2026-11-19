using System.Text.Json;
using HRManagement.API.AI.Authorization;
using HRManagement.API.AI.Models;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Attendance;

namespace HRManagement.API.AI.Tools
{
    public class HrmsAttendanceTools
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly HrmsAuthorizationService _authService;

        public HrmsAttendanceTools(
            IAttendanceRepository attendanceRepository,
            IEmployeeRepository employeeRepository,
            HrmsAuthorizationService authService)
        {
            _attendanceRepository = attendanceRepository;
            _employeeRepository = employeeRepository;
            _authService = authService;
        }

        public List<ToolDefinition> GetTools()
        {
            return new List<ToolDefinition>
            {
                new ToolDefinition
                {
                    Name = "get_employee_attendance",
                    Description = "Get attendance records (punches, status, in/out times) for an employee. Employees can only access their own attendance.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Employee ID (Admin only; defaults to logged-in user)" },
                            fromDate = new { type = "string", description = "Start date in YYYY-MM-DD format (default: 1st of current month)" },
                            toDate = new { type = "string", description = "End date in YYYY-MM-DD format (default: today)" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int targetId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : context.IntEmployeeId;
                        int effectiveId = _authService.GetEffectiveEmployeeId(context, targetId);

                        var now = DateTime.Now;
                        DateTime fromDate = new DateTime(now.Year, now.Month, 1);
                        DateTime toDate = now.Date;

                        if (input.TryGetProperty("fromDate", out var fromProp) && DateTime.TryParse(fromProp.GetString(), out var fVal))
                            fromDate = fVal;
                        if (input.TryGetProperty("toDate", out var toProp) && DateTime.TryParse(toProp.GetString(), out var tVal))
                            toDate = tVal;

                        var req = new GetEmployeeAttendanceRequest
                        {
                            EmployeeId = effectiveId,
                            FromDate = fromDate,
                            ToDate = toDate
                        };

                        var res = await _attendanceRepository.GetEmployeeAttendance(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_today_attendance_summary",
                    Description = "Get summary metrics for today's company-wide attendance (total present, absent, on-leave). Admin and Super Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            companyId = new { type = "integer", description = "Company ID (default: 5)" },
                            branchIds = new { type = "string", description = "Comma-separated branch IDs (optional)" },
                            attendanceDate = new { type = "string", description = "Date in YYYY-MM-DD format (default: today)" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can view company-wide attendance summaries." };
                        }

                        int companyId = input.TryGetProperty("companyId", out var cProp) && cProp.TryGetInt32(out var cVal) ? cVal : 5;
                        string? branchIds = input.TryGetProperty("branchIds", out var bProp) ? bProp.GetString() : null;
                        DateTime attendanceDate = DateTime.Today;

                        if (input.TryGetProperty("attendanceDate", out var dProp) && DateTime.TryParse(dProp.GetString(), out var dVal))
                            attendanceDate = dVal;

                        var req = new GetAttendanceDashboardRequest
                        {
                            CompanyId = companyId,
                            BranchIds = branchIds,
                            AttendanceDate = attendanceDate
                        };

                        var res = await _employeeRepository.GetAttendanceDashboard(req);
                        return res.Data ?? res.Message;
                    }
                }
            };
        }
    }
}
