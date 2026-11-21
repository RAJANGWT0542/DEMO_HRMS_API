using HRManagement.API.AI.Models;

namespace HRManagement.API.AI.Providers
{
    public interface ILlmProvider
    {
        string ProviderName { get; }
        Task<ChatMessage> ChatAsync(List<ChatMessage> messages, List<object> tools, CancellationToken cancellationToken = default);
    }
}
