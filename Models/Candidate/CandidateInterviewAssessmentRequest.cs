namespace HRManagement.API.Models
{
    public class CandidateInterviewAssessmentRequest
    {
        public int? AssessmentId { get; set; }

        public int CandidateInterviewId { get; set; }

        public string? ParameterName { get; set; }

        public int? Rating { get; set; }

        public string? Remarks { get; set; }

        public int? CreatedBy { get; set; }

        public int? ModifiedBy { get; set; }
    }
}