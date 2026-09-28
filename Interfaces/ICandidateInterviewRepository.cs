using HRManagement.API.Models;
using HRManagement.API.Models.Candidate;

namespace HRManagement.API.Interfaces
{
    public interface ICandidateInterviewRepository
    {
        Task<dynamic> RegisterCandidateAsync(RegisterCandidateRequest request);
        Task<dynamic> SaveCandidateExperienceAsync(CandidateExperienceRequest request);
        Task<IEnumerable<dynamic>> GetCandidateExperienceAsync(int candidateInterviewId);
        Task<dynamic> SaveCandidateSkillAsync(CandidateSkillRequest request);
        Task<dynamic> GetCandidateSkillAsync(int candidateInterviewId);

        Task<dynamic> SaveDocumentAsync(InterviewDocumentMasterRequest request);

        Task<IEnumerable<dynamic>> GetDocumentsAsync();
        Task<dynamic> SaveCandidateDocumentVerificationAsync(CandidateDocumentVerificationRequest request);
        Task<IEnumerable<dynamic>> GetCandidateDocumentVerificationAsync(int candidateInterviewId);
        Task<dynamic> DeleteCandidateDocumentVerificationAsync(int candidateDocumentVerificationId);
        Task<dynamic> SaveAssessmentAsync(CandidateInterviewAssessmentRequest request);
        Task<IEnumerable<dynamic>> GetAssessmentAsync(int candidateInterviewId);
        Task<dynamic> DeleteAssessmentAsync(int assessmentId);
        Task<dynamic> SaveCandidateInterviewFinalAsync(SaveCandidateInterviewFinalRequest request);
        Task<dynamic> GetCandidateInterviewFinalAsync(GetCandidateInterviewRequest request);
        Task<dynamic> ConvertSelectedCandidateToEmployeeAsync(ConvertSelectedCandidateRequest request);
        Task<dynamic> UpdateCandidateInterviewStatusAsync(UpdateCandidateInterviewStatusRequest request);

        Task<dynamic> DeactivateCandidateInterviewAsync(int candidateInterviewId, int? modifiedBy);
    }
}
