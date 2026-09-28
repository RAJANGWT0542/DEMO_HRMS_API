namespace HRManagement.API.Models
{
    public class SaveCandidateInterviewFinalRequest
    {
        // =====================================================
        // CANDIDATE INFORMATION
        // =====================================================
        public int? CandidateInterviewId { get; set; }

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

        // Complete Base64 / Data URL
        public string? ProfilePhoto { get; set; }


        // =====================================================
        // SKILLS
        // =====================================================

        public string? SkillNames { get; set; }


        // =====================================================
        // FINAL RECOMMENDATION
        // =====================================================

        public string? FinalRecommendation { get; set; }

        public string? OtherRecommendation { get; set; }

        public string? RejectionReason { get; set; }


        // =====================================================
        // EDUCATION
        // =====================================================

        public List<CandidateEducationItem>? Education { get; set; }


        // =====================================================
        // EXPERIENCE
        // =====================================================

        public List<CandidateExperienceItem>? Experience { get; set; }


        // =====================================================
        // DOCUMENTS
        // =====================================================

        public List<CandidateDocumentItem>? Documents { get; set; }


        // =====================================================
        // ASSESSMENT
        // =====================================================

        public List<CandidateAssessmentItem>? Assessments { get; set; }


        // =====================================================
        // USER
        // =====================================================

        public int? CreatedBy { get; set; }
    }


    public class CandidateEducationItem
    {
        public string? CourseDegree { get; set; }

        public string? BoardUniversity { get; set; }

        public int? YearOfPassing { get; set; }

        public decimal? PercentageCGPA { get; set; }
    }


    public class CandidateExperienceItem
    {
        public string? OrganizationName { get; set; }

        public string? Designation { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public string? TotalDuration { get; set; }
    }


    public class CandidateDocumentItem
    {
        public int DocumentId { get; set; }

        public bool IsVerified { get; set; }

        public string? OtherDocument { get; set; }

        public string? Remarks { get; set; }

        public int? VerifiedBy { get; set; }

        public DateTime? VerifiedDate { get; set; }
    }


    public class CandidateAssessmentItem
    {
        public string? ParameterName { get; set; }

        public int? Rating { get; set; }

        public string? Remarks { get; set; }
    }
}