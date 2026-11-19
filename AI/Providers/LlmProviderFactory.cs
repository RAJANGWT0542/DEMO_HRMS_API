using Microsoft.Extensions.DependencyInjection;

namespace HRManagement.API.AI.Providers
{
    public class LlmProviderFactory : ILlmProviderFactory
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;

        public LlmProviderFactory(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
        }

        public ILlmProvider GetProvider()
        {
            return GetProvider(null);
        }

        public ILlmProvider GetProvider(string? providerName)
        {
            var requested = (providerName ?? _configuration["AiSettings:Provider"] ?? "Auto").Trim().ToLowerInvariant();

            // Explicit provider selection
            if (requested == "gemini")
            {
                return _serviceProvider.GetRequiredService<GeminiLlmProvider>();
            }
            if (requested == "openai" || requested == "gpt")
            {
                return _serviceProvider.GetRequiredService<OpenAiLlmProvider>();
            }

            // "Auto" detection mode: inspect configured keys
            var geminiKey = _configuration["AiSettings:GeminiApiKey"];
            if (string.IsNullOrWhiteSpace(geminiKey))
                geminiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

            var openAiKey = _configuration["AiSettings:OpenAiApiKey"];
            if (string.IsNullOrWhiteSpace(openAiKey))
                openAiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

            var genericKey = _configuration["AiSettings:ApiKey"];

            // 1. If Gemini key specifically set, use Gemini
            if (!string.IsNullOrWhiteSpace(geminiKey) && !geminiKey.Contains("YOUR_GEMINI"))
            {
                return _serviceProvider.GetRequiredService<GeminiLlmProvider>();
            }

            // 2. If OpenAI key specifically set, use OpenAI
            if (!string.IsNullOrWhiteSpace(openAiKey) && !openAiKey.Contains("YOUR_OPENAI"))
            {
                return _serviceProvider.GetRequiredService<OpenAiLlmProvider>();
            }

            // 3. If single generic ApiKey is provided, auto-detect by prefix
            if (!string.IsNullOrWhiteSpace(genericKey) && !genericKey.Contains("YOUR_"))
            {
                if (genericKey.StartsWith("AIza", StringComparison.OrdinalIgnoreCase))
                {
                    return _serviceProvider.GetRequiredService<GeminiLlmProvider>();
                }
                if (genericKey.StartsWith("sk-", StringComparison.OrdinalIgnoreCase))
                {
                    return _serviceProvider.GetRequiredService<OpenAiLlmProvider>();
                }
            }

            // Default fallback: Gemini if configured, otherwise OpenAI
            if (!string.IsNullOrWhiteSpace(geminiKey))
            {
                return _serviceProvider.GetRequiredService<GeminiLlmProvider>();
            }

            return _serviceProvider.GetRequiredService<OpenAiLlmProvider>();
        }
    }
}
