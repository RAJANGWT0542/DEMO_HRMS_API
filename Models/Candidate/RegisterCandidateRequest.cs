namespace HRManagement.API.Models.Candidate
{
    public class RegisterCandidateRequest
    {
        public string? CandidateName { get; set; }
        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public string? MobileNumber { get; set; }
        public string? Email { get; set; }

        public string? PositionAppliedFor { get; set; }

        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public int? DesignationId { get; set; }

        public DateTime? ApplicationDate { get; set; }

        public DateTime? InterviewDate { get; set; }
        public TimeSpan? InterviewTime { get; set; }

        public string? SourceOfApplication { get; set; }
        public string? CurrentLocation { get; set; }

        public decimal? ExpectedCTC { get; set; }
        public decimal? CurrentCTC { get; set; }

        public string? NoticePeriod { get; set; }

        public int? TotalExperienceYears { get; set; }
        public int? TotalExperienceMonths { get; set; }

        public string? ProfilePhoto { get; set; }
        public int? CreatedBy { get; set; }
    }
}