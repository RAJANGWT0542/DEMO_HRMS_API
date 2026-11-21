using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using HRManagement.API.AI.Models;

namespace HRManagement.API.AI.Providers
{
    public class OpenAiLlmProvider : ILlmProvider
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public string ProviderName => "OpenAI";

        public OpenAiLlmProvider(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<ChatMessage> ChatAsync(
            List<ChatMessage> messages,
            List<object> tools,
            CancellationToken cancellationToken = default)
        {
            var apiKey = _configuration["AiSettings:OpenAiApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
                apiKey = _configuration["AiSettings:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
                apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

            var baseUrl = _configuration["AiSettings:OpenAiBaseUrl"] 
                ?? _configuration["AiSettings:BaseUrl"] 
                ?? "https://api.openai.com/v1";

            var model = _configuration["AiSettings:OpenAiModel"] 
                ?? _configuration["AiSettings:Model"] 
                ?? "gpt-4o-mini";

            if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Contains("YOUR_OPENAI"))
            {
                return new ChatMessage
                {
                    Role = "assistant",
                    Content = "⚠️ **OpenAI Notice:** Neither `OpenAiApiKey` nor `ApiKey` is configured in `appsettings.json`. Please supply a valid OpenAI API key or switch to Gemini."
                };
            }

            var requestBody = new Dictionary<string, object>
            {
                ["model"] = model,
                ["messages"] = messages,
                ["temperature"] = 0.2
            };

            if (tools.Count > 0)
            {
                requestBody["tools"] = tools;
                requestBody["tool_choice"] = "auto";
            }

            var endpoint = baseUrl.TrimEnd('/') + "/chat/completions";
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = new StringContent(
                JsonSerializer.Serialize(requestBody, JsonOptions),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.SendAsync(request, cancellationToken);
            var responseString = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                if (responseString.Contains("insufficient_quota", StringComparison.OrdinalIgnoreCase) || 
                    responseString.Contains("credit_balance_exhausted", StringComparison.OrdinalIgnoreCase) || 
                    (int)response.StatusCode == 429)
                {
                    return new ChatMessage
                    {
                        Role = "assistant",
                        Content = "⚠️ **OpenAI Notice:** You have no remaining credits on this OpenAI API key (`credit_balance_exhausted`). Please recharge credits at [OpenAI Billing](https://platform.openai.com/settings/organization/billing/) or switch back to Google Gemini."
                    };
                }
                throw new Exception($"OpenAI Error ({response.StatusCode}): {responseString}");
            }

            using var doc = JsonDocument.Parse(responseString);
            var root = doc.RootElement;
            var choice = root.GetProperty("choices")[0];
            var messageElement = choice.GetProperty("message");

            var resultMsg = new ChatMessage
            {
                Role = messageElement.GetProperty("role").GetString() ?? "assistant",
                Content = messageElement.TryGetProperty("content", out var contentProp) && contentProp.ValueKind == JsonValueKind.String
                    ? contentProp.GetString()
                    : null
            };

            if (messageElement.TryGetProperty("tool_calls", out var toolCallsElement) &&
                toolCallsElement.ValueKind == JsonValueKind.Array)
            {
                resultMsg.ToolCalls = new List<ToolCall>();
                foreach (var tc in toolCallsElement.EnumerateArray())
                {
                    var fn = tc.GetProperty("function");
                    string rawArgs = "{}";
                    if (fn.TryGetProperty("arguments", out var argsProp))
                    {
                        rawArgs = argsProp.ValueKind == JsonValueKind.String
                            ? argsProp.GetString() ?? "{}"
                            : argsProp.GetRawText();
                    }

                    resultMsg.ToolCalls.Add(new ToolCall
                    {
                        Id = tc.TryGetProperty("id", out var idProp) ? idProp.GetString() ?? Guid.NewGuid().ToString() : Guid.NewGuid().ToString(),
                        Type = "function",
                        Function = new FunctionCall
                        {
                            Name = fn.TryGetProperty("name", out var nameProp) ? nameProp.GetString() ?? string.Empty : string.Empty,
                            Arguments = rawArgs
                        }
                    });
                }
            }

            return resultMsg;
        }
    }
}
