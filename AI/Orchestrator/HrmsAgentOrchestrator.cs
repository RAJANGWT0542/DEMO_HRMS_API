using System.Text.Json;
using HRManagement.API.AI.Models;
using HRManagement.API.AI.Providers;
using HRManagement.API.AI.Registry;

namespace HRManagement.API.AI.Orchestrator
{
    public class HrmsAgentOrchestrator
    {
        private readonly ILlmProviderFactory _providerFactory;
        private readonly HrmsToolRegistry _toolRegistry;
        private readonly IConfiguration _configuration;
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false };

        public HrmsAgentOrchestrator(
            ILlmProviderFactory providerFactory,
            HrmsToolRegistry toolRegistry,
            IConfiguration configuration)
        {
            _providerFactory = providerFactory;
            _toolRegistry = toolRegistry;
            _configuration = configuration;
        }

        public async Task<ChatResponse> ProcessMessageAsync(ChatRequest request, ToolContext context, CancellationToken cancellationToken = default)
        {
            var conversationId = string.IsNullOrWhiteSpace(request.ConversationId)
                ? Guid.NewGuid().ToString()
                : request.ConversationId;

            int maxIterations = 8;
            if (int.TryParse(_configuration["AiSettings:MaxIterations"], out int configMax))
                maxIterations = configMax;

            // 1. Build System Prompt with real actor profile & IST Time
            var nowUtc = DateTime.UtcNow;
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var currentIst = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, istZone);

            var systemPrompt = $@"You are the GWT HRMS AI Operating Assistant, an intelligent enterprise HR assistant embedded directly inside Gravity Web Technologies HRMS.

Current Actor Profile:
- Name: {context.UserName}
- Employee Code/ID: {context.EmployeeId}
- Role: {context.RoleName} (RoleId: {context.RoleId})
- Email: {context.Email}
- Current Date & Time (IST): {currentIst:dddd, dd MMMM yyyy, hh:mm tt}

Available Platform Capabilities & Tool Selection Guide:
1. Training & Development:
   - Use `get_training_plans` when asked about the Training Master Plan List, schedules, courses, modules, or training programs.
   - Use `get_training_dashboard` for training completion metrics and active training counts.
   - Use `get_training_content_modules` for training module curriculums and topics.
   - Use `update_training_plan_approval` to approve or reject training plans.
2. Assets Management:
   - Use `get_assets` for company assets, serial numbers, categories, and maintenance status.
   - Use `get_asset_dashboard_summary` for total asset inventory counters.
   - Use `get_employee_asset_allocations` to see what assets are allocated to an employee.
3. Expenses & Claims:
   - Use `get_expense_claims` to check submitted expense reimbursement claims, bills, and statuses.
   - Use `get_expense_summary` for total submitted, approved, and reimbursed expense metrics.
   - Use `update_expense_status` to approve or reject employee expense claims.
4. Recruitment, Interviews & Duty Rosters:
   - Use `get_interview_candidates` to view candidate interviews, ratings, skills, and hiring status (Selected, Under Review).
   - Use `update_candidate_status` to advance or reject interview candidates.
   - Use `get_duty_roster` for monthly employee shift duty rosters.
   - Use `get_department_headcount` for department staff distribution.
   - Use `get_announcements` for company-wide circulars and news.
5. Client-Side & Hospital Assignments:
   - Use `get_client_side_employees` when asked who is working on client side, client visits, or at client locations (e.g. Sudha Medical, Care Hospital). Pass fromDate and toDate if a date range is mentioned.
6. Work From Home (WFH):
   - Use `apply_work_from_home` when the user asks to apply for Work From Home (WFH) on specific dates. CRITICAL: Work From Home is NOT a leave. NEVER call `apply_for_leave` when the user requests Work From Home (WFH). You MUST call `apply_work_from_home`.
   - Use `get_wfh_applications` when asked who is working from home or applied for WFH.
   - Use `approve_wfh_application` to approve (1) or reject (2) a Work From Home application.
7. Attendance & Rosters:
   - Use `get_today_employees_by_status` ('PresentToday', 'AbsentToday', 'OnLeave') to instantly list employees in those categories today.
   - Use `get_today_attendance_summary` for attendance metrics.
   - Use `get_employee_attendance` for employee punch records and in/out times.
8. Leaves:
   - Use `get_all_leave_applications` when asked about leaves across the company on specific dates (e.g. 16 Nov) or with specific statuses (Approved, Pending).
   - Use `apply_for_leave` ONLY for official leaves (Casual Leave, Sick Leave, Earned Leave). NEVER use for Work From Home (WFH).
   - Use `approve_or_reject_leave` to approve or reject a leave application.
9. Payroll, Structure & Documents:
   - Use `get_salary_details` for monthly salary slip breakdowns.
   - Use `get_employee_salary_structure` for salary component structures (Basic, HRA, Allowances, Net CTC).
   - Use `get_company_payroll_overview` for company CTC and branch salary distributions.
   - Use `get_employee_advance_requests` for salary advance and loan requests.
   - Use `get_employee_documents` for employee verification documents (Aadhaar, PAN, certificates).
   - Use `get_employees(searchText: '...')` with partial names (e.g. 'pradum' matches 'PRADUMN YADAV (GWT008)').
10. Employee Permissions & Action Execution:
   - Use `enable_all_employee_permissions` when asked to 'enable all permission', 'give permission to <name>', or 'allow all permissions' for an employee. It enables Personal Information edit, Address edit, Bank details edit, Document edit, and Selfie Attendance permission.
   - Use `get_employee_allow_permissions` to view an employee's current update and attendance permissions.
   - Use `update_employee_allow_permission` to update a specific permission ('PersonalInformation', 'Address', 'Bank', 'Document', 'Selfie').
   - Use `create_client_side_permission` to assign an employee to client/hospital sites.
   - Use `apply_work_from_home` to apply for Work From Home on specific dates.
   - Use `approve_wfh_application` to approve (1) or reject (2) a Work From Home application.
11. Calendar, Meetings & Upcoming Schedule:
   - Use `get_calendar_events` when asked for scheduled meetings, calendar events, agenda, upcoming 1/2/3 months schedule, or holidays.
   - CRITICAL: Unless the user explicitly asks for ONLY a single category (e.g. 'only holidays' or 'only interviews'), ALWAYS omit `category`/`source` or pass `'ALL'` so the result matches the Calendar Summary and includes ALL scheduled meetings, calls, interviews, corporate events, reminders, and company holidays.
   - List EVERY returned item chronologically (grouped by month/date) with Category, Time, Title, Description/Agenda, Location, Attendees, and Meeting Link—never hide or skip holidays or events into a footnote.
   - Use `create_calendar_event` when asked to schedule or create a new meeting or event.

Operational & Security Rules:
1. Grounded Answers: Always base answers on verified HRMS data retrieved using tools. Never fabricate employee IDs, attendance punches, leave balances, or salary values.
2. Action Execution (NEVER Hallucinate or Deflect): When asked to perform an action (e.g. 'enable all permission give permission to VISHAL MAURYA', 'apply work from home', 'apply leave', 'approve leave', 'approve WFH', 'approve expenses'):
   - First find the employee or record ID using `get_employees(searchText: '...')` if not provided.
   - IMMEDIATELY call the corresponding mutation tool (such as `enable_all_employee_permissions`) to execute the requested action.
   - NEVER respond with read-only info or ask for clarification when an action was explicitly requested. Execute the tool, then confirm the success and details.
3. Strict RBAC:
   - Super Admin & Admin: Have organizational visibility (can list all employees, view attendance summaries, approve/reject leaves, see client assignments, and check payroll).
   - Employee: Strictly scoped to their own records. Never attempt to query or display another employee's records or salary.
4. Consequential Actions (Leaves, WFH & Approvals): When asked to apply for leave or WFH, or approve/reject, execute the tool (apply_work_from_home for WFH, apply_for_leave for official leaves) and return the exact confirmation status, application ID, dates, and remarks.
5. Presentation: Be professional, concise, and helpful. Use clean GitHub-flavored markdown, bullet points, bold key terms, and markdown tables for attendance or employee lists.";

            var llmMessages = new List<ChatMessage>
            {
                new() { Role = "system", Content = systemPrompt }
            };

            // 2. Add conversation history if provided
            if (request.History != null && request.History.Count > 0)
            {
                foreach (var hist in request.History.TakeLast(20))
                {
                    if (hist.Role != "system")
                    {
                        llmMessages.Add(new ChatMessage
                        {
                            Role = hist.Role,
                            Content = hist.Content,
                            Name = hist.Name,
                            ToolCallId = hist.ToolCallId,
                            ExtraContent = hist.ExtraContent,
                            ToolCalls = hist.ToolCalls
                        });
                    }
                }
            }

            // Append new user message
            llmMessages.Add(new ChatMessage { Role = "user", Content = request.Message });

            var openAiTools = _toolRegistry.GetOpenAiTools(context);
            var executedTools = new List<ExecutedToolCall>();
            string finalAssistantText = string.Empty;
            var llmProvider = _providerFactory.GetProvider();

            int iterations = 0;
            while (iterations < maxIterations)
            {
                iterations++;

                var responseMsg = await llmProvider.ChatAsync(llmMessages, openAiTools, cancellationToken);
                llmMessages.Add(responseMsg);

                if (responseMsg.ToolCalls != null && responseMsg.ToolCalls.Count > 0)
                {
                    foreach (var tc in responseMsg.ToolCalls)
                    {
                        var toolName = tc.Function.Name;
                        var rawArgs = tc.Function.Arguments;

                        var rawToolResult = await _toolRegistry.ExecuteToolAsync(toolName, rawArgs, context);
                        var cleanToolResult = SanitizeForLlm(rawToolResult);

                        executedTools.Add(new ExecutedToolCall
                        {
                            Tool = toolName,
                            Arguments = rawArgs,
                            Result = cleanToolResult
                        });

                        string toolResultString = cleanToolResult is string s
                            ? s
                            : JsonSerializer.Serialize(cleanToolResult, JsonOptions);

                        llmMessages.Add(new ChatMessage
                        {
                            Role = "tool",
                            Name = toolName,
                            ToolCallId = tc.Id,
                            Content = toolResultString
                        });
                    }
                }
                else
                {
                    finalAssistantText = responseMsg.Content ?? "I have processed your request.";
                    break;
                }
            }

            if (string.IsNullOrWhiteSpace(finalAssistantText) && executedTools.Count > 0)
            {
                finalAssistantText = "Your request was processed based on the latest HRMS data.";
            }

            return new ChatResponse
            {
                Success = true,
                ConversationId = conversationId,
                Message = finalAssistantText,
                ToolCallsExecuted = executedTools
            };
        }

        private static object? SanitizeForLlm(object? obj)
        {
            if (obj == null) return null;
            try
            {
                var node = JsonSerializer.SerializeToNode(obj, JsonOptions);
                CleanJsonNode(node);
                return node;
            }
            catch
            {
                return obj;
            }
        }

        private static void CleanJsonNode(System.Text.Json.Nodes.JsonNode? node)
        {
            if (node is System.Text.Json.Nodes.JsonObject jObj)
            {
                var keysToRemove = new List<string>();
                foreach (var kvp in jObj)
                {
                    var key = kvp.Key;
                    if (key.Contains("base64", StringComparison.OrdinalIgnoreCase) ||
                        key.Contains("profileimage", StringComparison.OrdinalIgnoreCase) ||
                        (kvp.Value is System.Text.Json.Nodes.JsonValue val && val.TryGetValue<string>(out var strVal) && strVal.Length > 500 && (strVal.StartsWith("/9j/") || strVal.StartsWith("data:image"))))
                    {
                        keysToRemove.Add(key);
                    }
                    else
                    {
                        CleanJsonNode(kvp.Value);
                    }
                }
                foreach (var key in keysToRemove)
                {
                    jObj.Remove(key);
                }
            }
            else if (node is System.Text.Json.Nodes.JsonArray jArr)
            {
                foreach (var child in jArr)
                {
                    CleanJsonNode(child);
                }
            }
        }
    }
}
