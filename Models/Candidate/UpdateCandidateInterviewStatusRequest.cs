namespace HRManagement.API.Models
{
    public class UpdateCandidateInterviewStatusRequest
    {
        public int CandidateInterviewId { get; set; }

        public string? CurrentStage { get; set; }

        public string? InterviewStatus { get; set; }

        public string? FinalRecommendation { get; set; }

        public string? OtherRecommendation { get; set; }

        public string? RejectionReason { get; set; }

        public string? InterviewPanelRemark { get; set; }


        public int? ModifiedBy { get; set; }
    }
}