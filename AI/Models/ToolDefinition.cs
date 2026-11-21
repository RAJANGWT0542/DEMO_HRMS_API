using System.Text.Json;

namespace HRManagement.API.AI.Models
{
    public class ToolDefinition
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public object ParametersSchema { get; set; } = new { type = "object", properties = new { } };
        public bool RequiresConfirmation { get; set; } = false;
        public Func<ToolContext, bool>? CanExecute { get; set; }
        public Func<JsonElement, ToolContext, Task<object>> ExecuteAsync { get; set; } = null!;
    }
}
