namespace HRManagement.API.Models.Notification
{
    public class TestPushNotificationRequest
    {
        public string FCMToken { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}