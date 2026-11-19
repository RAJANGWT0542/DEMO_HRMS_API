namespace HRManagement.API.AI.Models
{
    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public string? ConversationId { get; set; }
        public List<ChatMessage>? History { get; set; }
    }

    public class ChatResponse
    {
        public bool Success { get; set; } = true;
        public string ConversationId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public List<ExecutedToolCall> ToolCallsExecuted { get; set; } = new();
    }

    public class ExecutedToolCall
    {
        public string Tool { get; set; } = string.Empty;
        public object? Arguments { get; set; }
        public object? Result { get; set; }
    }
}
