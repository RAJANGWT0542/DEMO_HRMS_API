namespace HRManagement.API.AI.Providers
{
    public interface ILlmProviderFactory
    {
        ILlmProvider GetProvider();
        ILlmProvider GetProvider(string? providerName);
    }
}
