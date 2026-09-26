namespace HRManagement.API.Models
{
    public class CandidateDocumentVerificationRequest
    {
        public int? CandidateDocumentVerificationId { get; set; }

        public int CandidateInterviewId { get; set; }

        public int DocumentId { get; set; }

        public bool IsVerified { get; set; } = false;

        public string? OtherDocument { get; set; }

        public string? Remarks { get; set; }

        public int? VerifiedBy { get; set; }

        public DateTime? VerifiedDate { get; set; }

        public int? CreatedBy { get; set; }
    }
}