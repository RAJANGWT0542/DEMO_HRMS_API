using System.Text.Json;
using HRManagement.API.AI.Models;
using HRManagement.API.AI.Tools;

namespace HRManagement.API.AI.Registry
{
    public class HrmsToolRegistry
    {
        private readonly Dictionary<string, ToolDefinition> _tools = new(StringComparer.OrdinalIgnoreCase);

        public HrmsToolRegistry(
            HrmsEmployeeTools employeeTools,
            HrmsAttendanceTools attendanceTools,
            HrmsLeaveTools leaveTools,
            HrmsPayrollAndHolidayTools payrollAndHolidayTools,
            HrmsWorkArrangementTools workArrangementTools,
            HrmsTrainingTools trainingTools,
            HrmsAssetsAndExpensesTools assetsAndExpensesTools,
            HrmsRecruitmentAndRosterTools recruitmentAndRosterTools,
            HrmsCalendarTools calendarTools)
        {
            RegisterAll(employeeTools.GetTools());
            RegisterAll(attendanceTools.GetTools());
            RegisterAll(leaveTools.GetTools());
            RegisterAll(payrollAndHolidayTools.GetTools());
            RegisterAll(workArrangementTools.GetTools());
            RegisterAll(trainingTools.GetTools());
            RegisterAll(assetsAndExpensesTools.GetTools());
            RegisterAll(recruitmentAndRosterTools.GetTools());
            RegisterAll(calendarTools.GetTools());
        }

        private void RegisterAll(IEnumerable<ToolDefinition> tools)
        {
            foreach (var tool in tools)
            {
                _tools[tool.Name] = tool;
            }
        }

        public List<ToolDefinition> GetToolsForContext(ToolContext context)
        {
            return _tools.Values
                .Where(t => t.CanExecute == null || t.CanExecute(context))
                .ToList();
        }

        public List<object> GetOpenAiTools(ToolContext context)
        {
            var allowedTools = GetToolsForContext(context);
            var result = new List<object>();

            foreach (var tool in allowedTools)
            {
                result.Add(new
                {
                    type = "function",
                    function = new
                    {
                        name = tool.Name,
                        description = tool.Description,
                        parameters = tool.ParametersSchema
                    }
                });
            }

            return result;
        }

        public async Task<object> ExecuteToolAsync(string name, string rawArgumentsJson, ToolContext context)
        {
            if (!_tools.TryGetValue(name, out var tool))
            {
                return new { error = $"Tool '{name}' is not recognized or not available." };
            }

            if (tool.CanExecute != null && !tool.CanExecute(context))
            {
                return new { error = $"Access Denied: You do not have permission to execute the '{name}' action." };
            }

            JsonElement argsElement;
            try
            {
                using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(rawArgumentsJson) ? "{}" : rawArgumentsJson);
                argsElement = doc.RootElement.Clone();
            }
            catch (Exception ex)
            {
                return new { error = $"Malformed arguments for tool '{name}': {ex.Message}" };
            }

            try
            {
                return await tool.ExecuteAsync(argsElement, context);
            }
            catch (Exception ex)
            {
                return new { error = $"Error executing '{name}': {ex.Message}" };
            }
        }
    }
}
