using System.Text.Json;
using HRManagement.API.AI.Authorization;
using HRManagement.API.AI.Models;
using HRManagement.API.Interfaces;
using HRManagement.API.Models;
using HRManagement.API.Models.Department;
using HRManagement.API.Models.Designation;
using HRManagement.API.Models.Employee;

namespace HRManagement.API.AI.Tools
{
    public class HrmsEmployeeTools
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly HrmsAuthorizationService _authService;

        public HrmsEmployeeTools(IEmployeeRepository employeeRepository, HrmsAuthorizationService authService)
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
                    Name = "get_my_profile",
                    Description = "Retrieve full profile and employee details for the currently logged-in user.",
                    ParametersSchema = new { type = "object", properties = new { } },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        var req = new EmployeeDetailsRequest { EmployeeId = context.IntEmployeeId };
                        var res = await _employeeRepository.GetEmployeeDetails(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_employees",
                    Description = "Search and list company employees with optional fuzzy search by name, employee code (e.g. GWT008), or department. Only accessible to Admin and Super Admin roles.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            searchText = new { type = "string", description = "Search query by name, employee code (e.g. GWT008, GWT014), or keyword (e.g. 'pradum', 'vishal', 'yadav')" },
                            companyId = new { type = "integer", description = "Company ID filter (default: 5)" },
                            branchId = new { type = "integer", description = "Branch ID filter" },
                            departmentId = new { type = "integer", description = "Department ID filter" },
                            designationId = new { type = "integer", description = "Designation ID filter" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can list all employees." };
                        }

                        string? searchText = input.TryGetProperty("searchText", out var sProp) ? sProp.GetString()?.Trim() : null;
                        int companyId = input.TryGetProperty("companyId", out var cProp) && cProp.TryGetInt32(out var cVal) ? cVal : 5;
                        int? branchId = input.TryGetProperty("branchId", out var bProp) && bProp.TryGetInt32(out var bVal) ? bVal : null;
                        int? departmentId = input.TryGetProperty("departmentId", out var dProp) && dProp.TryGetInt32(out var dVal) ? dVal : null;
                        int? designationId = input.TryGetProperty("designationId", out var desProp) && desProp.TryGetInt32(out var desVal) ? desVal : null;

                        var req = new EmployeeFilterRequest
                        {
                            CompanyId = companyId,
                            BranchId = branchId,
                            DepartmentId = departmentId,
                            DesignationId = designationId,
                            CreatedBy = context.UserId
                        };

                        var res = await _employeeRepository.GetEmployees(req);
                        if (!string.IsNullOrWhiteSpace(searchText) && res.Data is System.Collections.IEnumerable rawEnum)
                        {
                            var tokens = searchText.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                            var matched = new List<object>();

                            foreach (var item in rawEnum)
                            {
                                string rowJson = JsonSerializer.Serialize(item);
                                using var doc = JsonDocument.Parse(rowJson);
                                var root = doc.RootElement;

                                string empName = root.TryGetProperty("EmployeeName", out var n) ? n.GetString() ?? "" : "";
                                string firstName = root.TryGetProperty("FirstName", out var fn) ? fn.GetString() ?? "" : "";
                                string lastName = root.TryGetProperty("LastName", out var ln) ? ln.GetString() ?? "" : "";
                                string code = root.TryGetProperty("EmployeeCode", out var c) ? c.GetString() ?? "" : "";
                                string dept = root.TryGetProperty("DepartmentName", out var d) ? d.GetString() ?? "" : "";
                                string desig = root.TryGetProperty("DesignationName", out var dg) ? dg.GetString() ?? "" : "";

                                string combined = $"{empName} {firstName} {lastName} {code} {dept} {desig}".ToLowerInvariant();

                                bool isMatch = tokens.Any(t =>
                                {
                                    string tLower = t.ToLowerInvariant();
                                    return combined.Contains(tLower) || (tLower.Length >= 4 && combined.Contains(tLower.Substring(0, 4)));
                                });

                                if (isMatch)
                                {
                                    matched.Add(item);
                                }
                            }

                            if (matched.Count > 0)
                            {
                                return matched;
                            }
                        }

                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_employee_details",
                    Description = "Fetch specific employee details by employee ID. Regular employees can only view their own profile.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "employeeId" },
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Target employee ID" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int targetId = input.TryGetProperty("employeeId", out var idProp) && idProp.TryGetInt32(out var idVal) ? idVal : context.IntEmployeeId;
                        int effectiveId = _authService.GetEffectiveEmployeeId(context, targetId);

                        var req = new EmployeeDetailsRequest { EmployeeId = effectiveId };
                        var res = await _employeeRepository.GetEmployeeDetails(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_company_structure",
                    Description = "Get the list of company departments and designations.",
                    ParametersSchema = new { type = "object", properties = new { } },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        var depts = await _employeeRepository.GetDepartments(new GetDepartmentsRequest());
                        var designations = await _employeeRepository.GetDesignations(new GetDesignationsRequest());

                        return new
                        {
                            departments = depts.Data,
                            designations = designations.Data
                        };
                    }
                },
                new ToolDefinition
                {
                    Name = "get_employee_documents",
                    Description = "Retrieve uploaded employee documents (e.g. Aadhaar, PAN, certificates, verification status) for an employee. Accessible to Admin (or employee for self).",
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

                        var req = new GetEmployeeDocumentsRequest { EmployeeId = effectiveId };
                        var res = await _employeeRepository.GetEmployeeDocuments(req);
                        return res.Data ?? res.Message;
                    }
                }
            };
        }
    }
}
