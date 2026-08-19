namespace HRManagement.API.Interfaces
{
    public interface IHtmlToPdfService
    {
        Task<byte[]> ConvertAsync(string html);
    }
}
