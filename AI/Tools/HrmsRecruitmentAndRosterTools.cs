using System.Text.Json;
using HRManagement.API.AI.Authorization;
using HRManagement.API.AI.Models;
using HRManagement.API.Interfaces;
using HRManagement.API.Models;
using HRManagement.API.Models.Candidate;

namespace HRManagement.API.AI.Tools
{
    public class HrmsRecruitmentAndRosterTools
    {
        private readonly ICandidateInterviewRepository _candidateRepository;
        private readonly IDutyRosterRepository _dutyRosterRepository;
        private readonly IAnnouncementRepository _announcementRepository;
        private readonly HrmsAuthorizationService _authService;

        public HrmsRecruitmentAndRosterTools(
            ICandidateInterviewRepository candidateRepository,
            IDutyRosterRepository dutyRosterRepository,
            IAnnouncementRepository announcementRepository,
            HrmsAuthorizationService authService)
        {
            _candidateRepository = candidateRepository;
            _dutyRosterRepository = dutyRosterRepository;
            _announcementRepository = announcementRepository;
            _authService = authService;
        }

        public List<ToolDefinition> GetTools()
        {
            return new List<ToolDefinition>
            {
                new ToolDefinition
                {
                    Name = "get_interview_candidates",
                    Description = "Retrieve candidate interviews, applicant details, evaluated skills, ratings, interview stages, and hiring outcomes ('Selected', 'Rejected', 'Under Review'). Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            companyId = new { type = "integer", description = "Company ID (default: 5)" },
                            branchId = new { type = "integer", description = "Branch ID (default: 1)" },
                            fromDate = new { type = "string", description = "Start date (YYYY-MM-DD)" },
                            toDate = new { type = "string", description = "End date (YYYY-MM-DD)" }
                        }
                    },
                    CanExecute = context => _authService.CanViewAllEmployees(context),
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanViewAllEmployees(context))
                        {
                            return new { error = "Access Denied: Only Admins can view recruitment and interview records." };
                        }

                        int companyId = input.TryGetProperty("companyId", out var cProp) && cProp.TryGetInt32(out var cVal) ? cVal : 5;
                        int branchId = input.TryGetProperty("branchId", out var bProp) && bProp.TryGetInt32(out var bVal) ? bVal : 1;
                        DateTime? fromDate = input.TryGetProperty("fromDate", out var fProp) && DateTime.TryParse(fProp.GetString(), out var fVal) ? fVal : (DateTime?)null;
                        DateTime? toDate = input.TryGetProperty("toDate", out var tProp) && DateTime.TryParse(tProp.GetString(), out var tVal) ? tVal : (DateTime?)null;

                        var req = new GetCandidateInterviewRequest
                        {
                            CompanyId = companyId,
                            BranchId = branchId,
                            FromDate = fromDate,
                            ToDate = toDate
                        };

                        var res = await _candidateRepository.GetCandidateInterviewFinalAsync(req);
                        return res;
                    }
                },
                new ToolDefinition
                {
                    Name = "update_candidate_status",
                    Description = "Update interview stage, round, or status for a job applicant (e.g. 'Selected', 'Rejected', 'Round 2 Scheduled'). Admin only.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "candidateInterviewId", "currentStage" },
                        properties = new
                        {
                            candidateInterviewId = new { type = "integer", description = "Candidate Interview ID" },
                            currentStage = new { type = "string", description = "Status / Stage: 'Selected', 'Rejected', 'Under Review', 'Interview Scheduled'" },
                            modifiedBy = new { type = "integer", description = "Admin user ID" }
                        }
                    },
                    CanExecute = context => _authService.CanApproveRejectLeave(context),
                    RequiresConfirmation = true,
                    ExecuteAsync = async (input, context) =>
                    {
                        if (!_authService.CanApproveRejectLeave(context))
                        {
                            return new { error = "Access Denied: Only Admins can update recruitment candidate status." };
                        }

                        if (!input.TryGetProperty("candidateInterviewId", out var cProp) || !cProp.TryGetInt32(out var candidateInterviewId))
                        {
                            return new { error = "Valid candidateInterviewId is required." };
                        }

                        string currentStage = input.TryGetProperty("currentStage", out var sProp) ? sProp.GetString() ?? "Selected" : "Selected";

                        var req = new UpdateCandidateInterviewStatusRequest
                        {
                            CandidateInterviewId = candidateInterviewId,
                            CurrentStage = currentStage,
                            ModifiedBy = context.UserId
                        };

                        var res = await _candidateRepository.UpdateCandidateInterviewStatusAsync(req);
                        return res;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_duty_roster",
                    Description = "Retrieve employee duty rosters, assigned shifts, monthly schedules, and department headcounts across branches.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            companyId = new { type = "integer", description = "Company ID (default: 5)" },
                            branchId = new { type = "integer", description = "Branch ID (default: 1)" },
                            year = new { type = "integer", description = "Year (default: current year)" },
                            month = new { type = "integer", description = "Month number 1-12 (default: current month)" },
                            departmentId = new { type = "integer", description = "Filter by Department ID (optional)" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        var now = DateTime.Now;
                        int companyId = input.TryGetProperty("companyId", out var cProp) && cProp.TryGetInt32(out var cVal) ? cVal : 5;
                        int branchId = input.TryGetProperty("branchId", out var bProp) && bProp.TryGetInt32(out var bVal) ? bVal : 1;
                        int year = input.TryGetProperty("year", out var yProp) && yProp.TryGetInt32(out var yVal) ? yVal : now.Year;
                        int month = input.TryGetProperty("month", out var mProp) && mProp.TryGetInt32(out var mVal) ? mVal : now.Month;
                        int? departmentId = input.TryGetProperty("departmentId", out var dProp) && dProp.TryGetInt32(out var dVal) ? dVal : (int?)null;

                        var req = new DutyRosterRequest
                        {
                            CompanyId = companyId,
                            BranchId = branchId,
                            Year = year,
                            Month = month,
                            DepartmentId = departmentId
                        };

                        var res = await _dutyRosterRepository.GetDutyRosterAsync(req);
                        return res;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_department_headcount",
                    Description = "Get employee headcount breakdown by department across company branches. Admin only.",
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
                            return new { error = "Access Denied: Only Admins can view headcount distribution." };
                        }

                        int companyId = input.TryGetProperty("companyId", out var cProp) && cProp.TryGetInt32(out var cVal) ? cVal : 5;
                        int branchId = input.TryGetProperty("branchId", out var bProp) && bProp.TryGetInt32(out var bVal) ? bVal : 1;

                        var res = await _dutyRosterRepository.GetDepartmentEmployeeCountAsync(companyId, branchId);
                        return res;
                    }
                },
                new ToolDefinition
                {
                    Name = "get_announcements",
                    Description = "Retrieve company-wide announcements, circulars, office notices, and published news.",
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
                        int? branchId = input.TryGetProperty("branchId", out var bProp) && bProp.TryGetInt32(out var bVal) ? bVal : (int?)null;

                        var req = new GetAnnouncementRequest
                        {
                            CompanyId = companyId,
                            BranchId = branchId
                        };

                        var res = await _announcementRepository.GetAnnouncementAsync(req);
                        return res;
                    }
                }
            };
        }
    }
}
