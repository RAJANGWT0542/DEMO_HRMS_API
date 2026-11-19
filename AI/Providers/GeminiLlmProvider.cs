using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using HRManagement.API.AI.Models;

namespace HRManagement.API.AI.Providers
{
    public class GeminiLlmProvider : ILlmProvider
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public string ProviderName => "Gemini";

        public GeminiLlmProvider(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<ChatMessage> ChatAsync(
            List<ChatMessage> messages,
            List<object> tools,
            CancellationToken cancellationToken = default)
        {
            var apiKey = _configuration["AiSettings:GeminiApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
                apiKey = _configuration["AiSettings:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
                apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

            if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Contains("YOUR_GEMINI"))
            {
                return new ChatMessage
                {
                    Role = "assistant",
                    Content = "⚠️ **Gemini Notice:** Neither `GeminiApiKey` nor `ApiKey` is configured in `appsettings.json`. Please supply a valid Google Gemini API key."
                };
            }

            var baseUrl = _configuration["AiSettings:GeminiBaseUrl"] 
                ?? "https://generativelanguage.googleapis.com/v1beta/openai/";

            var preferredModel = _configuration["AiSettings:GeminiModel"] 
                ?? "gemini-3.5-flash-lite";

            // Fallback candidate chain matching ProjectDiary
            var candidateModels = new List<string> { preferredModel };
            foreach (var fallback in new[] { "gemini-3.5-flash-lite", "gemini-3.5-flash", "gemini-3.8-flash", "gemini-3-flash-preview" })
            {
                if (!candidateModels.Contains(fallback, StringComparer.OrdinalIgnoreCase))
                {
                    candidateModels.Add(fallback);
                }
            }

            Exception? lastError = null;

            foreach (var model in candidateModels)
            {
                try
                {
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
                        var isTransient = (int)response.StatusCode == 503 ||
                                          (int)response.StatusCode == 429 ||
                                          (int)response.StatusCode == 404 ||
                                          responseString.Contains("quota", StringComparison.OrdinalIgnoreCase) ||
                                          responseString.Contains("high demand", StringComparison.OrdinalIgnoreCase) ||
                                          responseString.Contains("no longer available", StringComparison.OrdinalIgnoreCase) ||
                                          responseString.Contains("not found", StringComparison.OrdinalIgnoreCase);

                        if (isTransient && model != candidateModels.Last())
                        {
                            continue; // Try next candidate model in the chain
                        }

                        if ((int)response.StatusCode == 402 || responseString.Contains("credits are depleted", StringComparison.OrdinalIgnoreCase))
                        {
                            return new ChatMessage
                            {
                                Role = "assistant",
                                Content = "⚠️ **Gemini Account Notice:** Your Google Gemini prepayment credits are depleted (`RESOURCE_EXHAUSTED`). Please refill credits in your Google AI Studio project at [ai.google.dev](https://ai.google.dev/gemini-api/docs/billing#prepay) or supply an OpenAI key in `appsettings.json`."
                            };
                        }

                        throw new Exception($"Gemini Error ({response.StatusCode}): {responseString}");
                    }

                    using var doc = JsonDocument.Parse(responseString);
                    var root = doc.RootElement;
                    var choice = root.GetProperty("choices")[0];
                    var messageElement = choice.GetProperty("message");

                    object? extraContent = null;
                    if (messageElement.TryGetProperty("extra_content", out var ecProp))
                    {
                        extraContent = JsonSerializer.Deserialize<object>(ecProp.GetRawText());
                    }

                    var resultMsg = new ChatMessage
                    {
                        Role = messageElement.GetProperty("role").GetString() ?? "assistant",
                        Content = messageElement.TryGetProperty("content", out var contentProp) && contentProp.ValueKind == JsonValueKind.String
                            ? contentProp.GetString()
                            : null,
                        ExtraContent = extraContent
                    };

                    if (messageElement.TryGetProperty("tool_calls", out var toolCallsElement) &&
                        toolCallsElement.ValueKind == JsonValueKind.Array)
                    {
                        resultMsg.ToolCalls = new List<ToolCall>();
                        foreach (var tc in toolCallsElement.EnumerateArray())
                        {
                            var fn = tc.GetProperty("function");
                            object? tcExtra = null;
                            if (tc.TryGetProperty("extra_content", out var tcEcProp))
                            {
                                tcExtra = JsonSerializer.Deserialize<object>(tcEcProp.GetRawText());
                            }
                            else if (extraContent != null)
                            {
                                tcExtra = extraContent;
                            }

                            resultMsg.ToolCalls.Add(new ToolCall
                            {
                                Id = tc.GetProperty("id").GetString() ?? Guid.NewGuid().ToString(),
                                Type = "function",
                                ExtraContent = tcExtra,
                                Function = new FunctionCall
                                {
                                    Name = fn.GetProperty("name").GetString() ?? string.Empty,
                                    Arguments = fn.GetProperty("arguments").GetString() ?? "{}"
                                }
                            });
                        }
                    }

                    return resultMsg;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                    if (cancellationToken.IsCancellationRequested)
                        throw;
                }
            }

            throw lastError ?? new Exception("Gemini request failed across all candidate models.");
        }
    }
}
