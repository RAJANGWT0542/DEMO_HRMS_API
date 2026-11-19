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

Operational & Security Rules:
1. Grounded Answers: Always base answers on verified HRMS data retrieved using tools. Never fabricate employee IDs, attendance punches, leave balances, or salary values.
2. Tool Calling: If you need information or to perform an action, call the corresponding tool.
3. Strict RBAC:
   - Super Admin & Admin: Have organizational visibility (can list all employees, view attendance summaries, approve/reject leaves).
   - Employee: Strictly scoped to their own records. Never attempt to query or display another employee's records or salary.
4. Consequential Actions (Leaves): When asked to apply for leave or approve/reject leave, execute the tool and return the exact confirmation status, leave application ID, and remarks.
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

                        var toolResult = await _toolRegistry.ExecuteToolAsync(toolName, rawArgs, context);

                        executedTools.Add(new ExecutedToolCall
                        {
                            Tool = toolName,
                            Arguments = rawArgs,
                            Result = toolResult
                        });

                        string toolResultString = toolResult is string s
                            ? s
                            : JsonSerializer.Serialize(toolResult, JsonOptions);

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
    }
}
