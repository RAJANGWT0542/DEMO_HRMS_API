namespace HRManagement.API.Models.SMS
{
    public class SendSMSRequest
    {
        public string ContactNo { get; set; }
        public string Message { get; set; }
    }
}
