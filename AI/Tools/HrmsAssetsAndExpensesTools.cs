using System.Text.Json;
using HRManagement.API.AI.Authorization;
using HRManagement.API.AI.Models;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Request;
using HRManagement.API.Models.Requests;

namespace HRManagement.API.AI.Tools
{
    public class HrmsAssetsAndExpensesTools
    {
        private readonly IAssetsRepository _assetsRepository;
        private readonly IEmployeeExpenseRepository _expenseRepository;
        private readonly HrmsAuthorizationService _authService;

        public HrmsAssetsAndExpensesTools(
            IAssetsRepository assetsRepository,
            IEmployeeExpenseRepository expenseRepository,
            HrmsAuthorizationService authService)
        {
            _assetsRepository = assetsRepository;
            _expenseRepository = expenseRepository;
            _authService = authService;
        }

        public List<ToolDefinition> GetTools()
        {
            return new List<ToolDefinition>
            {
                new ToolDefinition
                {
                    Name = "get_assets",
                    Description = "Retrieve company assets, asset codes, categories, assignees, serial numbers, locations, and maintenance status. Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            assetId = new { type = "integer", description = "Filter by specific Asset ID" },
                            categoryId = new { type = "integer", description = "Filter by Asset Category ID" },
                            branchId = new { type = "integer", description = "Filter by Branch ID" },
                            status = new { type = "string", description = "Filter by status: 'In Use', 'Available', 'Under Repair', 'Scrap'" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can view company assets." };
                        }

                        int? assetId = input.TryGetProperty("assetId", out var aProp) && aProp.TryGetInt32(out var aVal) ? aVal : null;
                        int? categoryId = input.TryGetProperty("categoryId", out var cProp) && cProp.TryGetInt32(out var cVal) ? cVal : null;
                        int? branchId = input.TryGetProperty("branchId", out var bProp) && bProp.TryGetInt32(out var bVal) ? bVal : null;
                        string? status = input.TryGetProperty("status", out var sProp) ? sProp.GetString() : null;

                        var req = new AssetRequest
                        {
                            AssetId = assetId,
                            CategoryId = categoryId,
                            BranchId = branchId,
                            AssetStatus = status
                        };

                        var res = await _assetsRepository.GetAssets(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_asset_dashboard_summary",
                    Description = "Get company-wide asset metrics: total assets, in-use, available stock, broken, and scrap assets. Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            branchIds = new { type = "string", description = "Comma-separated branch IDs (optional)" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can view asset dashboard." };
                        }

                        string branchIds = input.TryGetProperty("branchIds", out var bProp) ? bProp.GetString() ?? string.Empty : string.Empty;

                        var req = new AssetDashboardSummaryRequest
                        {
                            BranchIds = branchIds
                        };

                        var res = await _assetsRepository.GetAssetDashboardSummary(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_employee_asset_allocations",
                    Description = "Retrieve company assets currently allocated to an employee (e.g. laptop, mobile, monitor, ID card).",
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

                        var req = new GetAssetAllocationsByEmployeeIdsRequest
                        {
                            EmployeeIds = effectiveId.ToString()
                        };

                        var res = await _assetsRepository.GetAssetAllocationsByEmployeeIds(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_expense_claims",
                    Description = "Retrieve employee expense reimbursement claims, claim amounts, submission dates, categories, and approval status.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            employeeId = new { type = "integer", description = "Filter by Employee ID (Admin only; defaults to current user)" },
                            claimId = new { type = "integer", description = "Filter by specific Claim ID (optional)" },
                            fromDate = new { type = "string", description = "Start date (YYYY-MM-DD)" },
                            toDate = new { type = "string", description = "End date (YYYY-MM-DD)" }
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

                        int? claimId = input.TryGetProperty("claimId", out var cProp) && cProp.TryGetInt32(out var cVal) ? cVal : (int?)null;
                        DateTime? fromDate = input.TryGetProperty("fromDate", out var fProp) && DateTime.TryParse(fProp.GetString(), out var fVal) ? fVal : (DateTime?)null;
                        DateTime? toDate = input.TryGetProperty("toDate", out var tProp) && DateTime.TryParse(tProp.GetString(), out var tVal) ? tVal : (DateTime?)null;

                        var req = new GetEmployeeExpenseRequest
                        {
                            ClaimId = claimId,
                            EmployeeId = targetId?.ToString(),
                            FromDate = fromDate,
                            ToDate = toDate
                        };

                        var res = await _expenseRepository.GetEmployeeExpense(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_expense_summary",
                    Description = "Get company-wide expense reimbursement summary: total submitted claims, total approved amount, pending amount, and reimbursed amount. Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            fromDate = new { type = "string", description = "Start date (YYYY-MM-DD)" },
                            toDate = new { type = "string", description = "End date (YYYY-MM-DD)" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can view expense summaries." };
                        }

                        DateTime? fromDate = input.TryGetProperty("fromDate", out var fProp) && DateTime.TryParse(fProp.GetString(), out var fVal) ? fVal : (DateTime?)null;
                        DateTime? toDate = input.TryGetProperty("toDate", out var tProp) && DateTime.TryParse(tProp.GetString(), out var tVal) ? tVal : (DateTime?)null;

                        var req = new EmployeeExpenseSummaryRequest
                        {
                            FromDate = fromDate,
                            ToDate = toDate
                        };

                        var res = await _expenseRepository.GetEmployeeExpenseSummary(req);
                        return res.Data ?? res.Message;
                    }
                },
                new ToolDefinition
                {
                    Name = "update_expense_status",
                    Description = "Approve or reject an employee expense reimbursement claim. Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "claimId", "status" },
                        properties = new
                        {
                            claimId = new { type = "integer", description = "Expense Claim ID" },
                            status = new { type = "string", description = "'Approved' or 'Rejected'" }
                        }
                    },
                    CanExecute = context => _authService.CanApproveRejectLeave(context),
                    RequiresConfirmation = true,
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanApproveRejectLeave(context))
                        {
                            return new { error = "Access Denied: Only Admins can approve or reject expenses." };
                        }

                        if (!input.TryGetProperty("claimId", out var cProp) || !cProp.TryGetInt32(out var claimId))
                        {
                            return new { error = "Valid claimId is required." };
                        }

                        string status = input.TryGetProperty("status", out var sProp) ? sProp.GetString() ?? "Approved" : "Approved";

                        var req = new UpdateEmployeeExpenseStatusRequest
                        {
                            ClaimId = claimId,
                            Status = status,
                            ApprovedBy = context.UserId
                        };

                        var res = await _expenseRepository.UpdateEmployeeExpenseStatus(req);
                        return res.Data ?? res.Message;
                    }
                }
            };
        }
    }
}
