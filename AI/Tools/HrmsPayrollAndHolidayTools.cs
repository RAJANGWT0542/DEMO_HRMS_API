using System.Text.Json;
using HRManagement.API.AI.Authorization;
using HRManagement.API.AI.Models;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Holiday;

namespace HRManagement.API.AI.Tools
{
    public class HrmsPayrollAndHolidayTools
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IHolidayRepository _holidayRepository;
        private readonly HrmsAuthorizationService _authService;

        public HrmsPayrollAndHolidayTools(
            IEmployeeRepository employeeRepository,
            IHolidayRepository holidayRepository,
            HrmsAuthorizationService authService)
        {
            _employeeRepository = employeeRepository;
            _holidayRepository = holidayRepository;
            _authService = authService;
        }

        public List<ToolDefinition> GetTools()
        {
            return new List<ToolDefinition>
            {
                new ToolDefinition
                {
                    Name = "get_salary_details",
                    Description = "Get employee salary breakdown for a specific month and year. Employees can only view their own salary.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "salaryMonth", "salaryYear" },
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Employee ID (Admin only; defaults to current user)" },
                            salaryMonth = new { type = "integer", description = "Month number (1-12)" },
                            salaryYear = new { type = "integer", description = "Year (e.g. 2026)" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int targetId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : context.IntEmployeeId;
                        int effectiveId = _authService.GetEffectiveEmployeeId(context, targetId);

                        int month = input.GetProperty("salaryMonth").GetInt32();
                        int year = input.GetProperty("salaryYear").GetInt32();

                        var req = new GetEmployeeSalaryMonthWiseRequest
                        {
                            EmployeeId = effectiveId,
                            SalaryMonth = month,
                            SalaryYear = year
                        };

                        var res = await _employeeRepository.GetEmployeeSalaryMonthWise(req);
                        return res ?? new { message = "No salary record found for this period." };
                    }
                },
                new ToolDefinition
                {
                    Name = "get_upcoming_holidays",
                    Description = "Get the list of upcoming company holidays for the current year.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            companyId = new { type = "integer", description = "Company ID (default: 5)" },
                            branchId = new { type = "integer", description = "Branch ID (default: 1)" },
                            year = new { type = "integer", description = "Year (default: current year)" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int companyId = input.TryGetProperty("companyId", out var cProp) && cProp.TryGetInt32(out var cVal) ? cVal : 5;
                        int branchId = input.TryGetProperty("branchId", out var bProp) && bProp.TryGetInt32(out var bVal) ? bVal : 1;
                        int year = input.TryGetProperty("year", out var yProp) && yProp.TryGetInt32(out var yVal) ? yVal : DateTime.Now.Year;

                        var req = new GetUpcomingHolidayRequest
                        {
                            CompanyId = companyId,
                            BranchId = branchId,
                            Year = year
                        };

                        var res = await _holidayRepository.GetUpcomingHolidays(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_employee_salary_structure",
                    Description = "Retrieve detailed salary structure (Basic Pay, HRA, Allowances, Gross, Deductions, Net CTC) for an employee. Accessible to Admin (or employee for self).",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Target employee ID (defaults to current user)" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int targetId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : context.IntEmployeeId;
                        int effectiveId = _authService.GetEffectiveEmployeeId(context, targetId);

                        var res = await _employeeRepository.GetEmployeeSalaryStructure(effectiveId);
                        return res ?? new { message = "No salary structure configured for this employee." };
                    }
                }
            };
        }
    }
}
