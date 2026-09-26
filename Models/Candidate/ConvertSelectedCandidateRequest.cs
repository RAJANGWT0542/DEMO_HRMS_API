namespace HRManagement.API.Models
{
    public class ConvertSelectedCandidateRequest
    {
        public int CandidateInterviewId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public int RoleId { get; set; }

        public int CreatedBy { get; set; }
    }
}