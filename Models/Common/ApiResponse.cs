namespace HRManagement.API.Models.Common
{
    public class ApiResponse
    {
        public bool Status { get; set; }

        public string Message { get; set; } = string.Empty;

        public string? Token { get; set; }

        public object? Data { get; set; }
    }

    public class ApiResponse<T>
    {
        public int Status { get; set; }

        public string Message { get; set; } = string.Empty;

        public string? Token { get; set; }

        public T? Data { get; set; }
        public object SignatureId { get; internal set; }
    }
}

