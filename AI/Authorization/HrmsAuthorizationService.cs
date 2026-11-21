using HRManagement.API.AI.Models;

namespace HRManagement.API.AI.Authorization
{
    public class HrmsAuthorizationService
    {
        public bool CanViewAllEmployees(ToolContext context)
        {
            return context.IsAdmin || context.IsSuperAdmin;
        }

        public bool CanAccessEmployeeRecord(ToolContext context, int targetEmployeeId)
        {
            if (context.IsAdmin || context.IsSuperAdmin)
                return true;

            return context.IntEmployeeId == targetEmployeeId || context.UserId == targetEmployeeId;
        }

        public bool CanApproveRejectLeave(ToolContext context)
        {
            return context.IsAdmin || context.IsSuperAdmin;
        }

        public bool CanViewPayroll(ToolContext context, int targetEmployeeId)
        {
            if (context.IsAdmin || context.IsSuperAdmin)
                return true;

            return context.IntEmployeeId == targetEmployeeId || context.UserId == targetEmployeeId;
        }

        public int GetEffectiveEmployeeId(ToolContext context, int? requestedId)
        {
            // Employees can NEVER query someone else's data, even if they ask the AI
            if (!context.IsAdmin && !context.IsSuperAdmin)
            {
                return context.IntEmployeeId;
            }

            return requestedId.HasValue && requestedId.Value > 0
                ? requestedId.Value
                : context.IntEmployeeId;
        }
    }
}
