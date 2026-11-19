using System.Text.Json;
using HRManagement.API.AI.Authorization;
using HRManagement.API.AI.Models;
using HRManagement.API.Models;
using HRManagement.API.Models.Training;
using HRManagement.API.Repositories.Interfaces;

namespace HRManagement.API.AI.Tools
{
    public class HrmsTrainingTools
    {
        private readonly ITrainingContentModuleRepository _trainingRepository;
        private readonly HrmsAuthorizationService _authService;

        public HrmsTrainingTools(
            ITrainingContentModuleRepository trainingRepository,
            HrmsAuthorizationService authService)
        {
            _trainingRepository = trainingRepository;
            _authService = authService;
        }

        public List<ToolDefinition> GetTools()
        {
            return new List<ToolDefinition>
            {
                new ToolDefinition
                {
                    Name = "get_training_plans",
                    Description = "Retrieve the Employee Training Master Plan list, schedules, modules, trainer details, and completion statuses across the company.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            planId = new { type = "integer", description = "Filter by specific Training Plan ID (optional)" },
                            companyId = new { type = "integer", description = "Company ID (default: 5)" },
                            branchId = new { type = "integer", description = "Branch ID (optional)" },
                            pageNumber = new { type = "integer", description = "Page number (default: 1)" },
                            pageSize = new { type = "integer", description = "Page size (default: 50)" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int? planId = input.TryGetProperty("planId", out var pProp) && pProp.TryGetInt32(out var pVal) ? pVal : null;
                        int companyId = input.TryGetProperty("companyId", out var cProp) && cProp.TryGetInt32(out var cVal) ? cVal : 5;
                        int? branchId = input.TryGetProperty("branchId", out var bProp) && bProp.TryGetInt32(out var bVal) ? bVal : null;
                        int pageNumber = input.TryGetProperty("pageNumber", out var pnProp) && pnProp.TryGetInt32(out var pnVal) ? pnVal : 1;
                        int pageSize = input.TryGetProperty("pageSize", out var psProp) && psProp.TryGetInt32(out var psVal) ? psVal : 50;

                        var req = new TrainingPlansWithModulesRequest
                        {
                            PlanId = planId,
                            CompanyId = companyId,
                            BranchId = branchId,
                            PageNumber = pageNumber,
                            PageSize = pageSize
                        };

                        var res = await _trainingRepository.GetTrainingPlansWithModulesAsync(req);
                        return res;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_training_dashboard",
                    Description = "Get training analytics and summary metrics: total training plans, completed trainings, upcoming schedules, and participant counts.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            companyId = new { type = "integer", description = "Company ID (default: 5)" },
                            branchId = new { type = "integer", description = "Branch ID (optional)" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int companyId = input.TryGetProperty("companyId", out var cProp) && cProp.TryGetInt32(out var cVal) ? cVal : 5;
                        int? branchId = input.TryGetProperty("branchId", out var bProp) && bProp.TryGetInt32(out var bVal) ? bVal : null;

                        var req = new TrainingDashboardRequest
                        {
                            CompanyId = companyId,
                            BranchId = branchId
                        };

                        var res = await _trainingRepository.GetTrainingDashboardAsync(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_training_content_modules",
                    Description = "Retrieve training curriculum modules, topics, descriptions, and learning materials.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            moduleId = new { type = "integer", description = "Specific module ID (optional)" },
                            companyId = new { type = "integer", description = "Company ID (default: 5)" },
                            branchId = new { type = "integer", description = "Branch ID (optional)" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        int? moduleId = input.TryGetProperty("moduleId", out var mProp) && mProp.TryGetInt32(out var mVal) ? mVal : null;
                        int companyId = input.TryGetProperty("companyId", out var cProp) && cProp.TryGetInt32(out var cVal) ? cVal : 5;
                        int? branchId = input.TryGetProperty("branchId", out var bProp) && bProp.TryGetInt32(out var bVal) ? bVal : null;

                        var req = new GetTrainingContentModulesRequest
                        {
                            ModuleId = moduleId,
                            CompanyId = companyId,
                            BranchId = branchId,
                            IsActive = true
                        };

                        var res = await _trainingRepository.GetTrainingContentModulesAsync(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "update_training_plan_approval",
                    Description = "Approve or reject an employee training plan. Restricted to Admin and Super Admin roles only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "planId", "isApproved" },
                        properties = new
                        {
                            planId = new { type = "integer", description = "Training Plan ID" },
                            isApproved = new { type = "boolean", description = "true to approve, false to reject" },
                            remarks = new { type = "string", description = "Approval or rejection remarks" }
                        }
                    },
                    CanExecute = context => _authService.CanApproveRejectLeave(context),
                    RequiresConfirmation = true,
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanApproveRejectLeave(context))
                        {
                            return new { error = "Access Denied: Only Admins can approve or reject training plans." };
                        }

                        if (!input.TryGetProperty("planId", out var pProp) || !pProp.TryGetInt32(out var planId))
                        {
                            return new { error = "Valid planId is required." };
                        }

                        bool isApproved = input.TryGetProperty("isApproved", out var aProp) && aProp.GetBoolean();
                        string remarks = input.TryGetProperty("remarks", out var rProp) ? rProp.GetString() ?? string.Empty : string.Empty;

                        var req = new UpdateTrainingPlanApprovalRequest
                        {
                            PlanId = planId,
                            Status = isApproved ? "Approved" : "Pending",
                            ApprovedBy = context.UserId
                        };

                        var res = await _trainingRepository.UpdateTrainingPlanApprovalAsync(req);
                        return res;
                    }
                }
            };
        }
    }
}
