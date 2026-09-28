using System.Data;
using System.Text.Json;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models;
using HRManagement.API.Models.Candidate;

namespace HRManagement.API.Repository
{
    public class CandidateInterviewRepository : ICandidateInterviewRepository
    {
        private readonly DapperContext _context;

        public CandidateInterviewRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<dynamic> RegisterCandidateAsync(RegisterCandidateRequest request)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CandidateName", request.CandidateName);
            parameters.Add("@Gender", request.Gender);
            parameters.Add("@DateOfBirth", request.DateOfBirth);
            parameters.Add("@MobileNumber", request.MobileNumber);
            parameters.Add("@Email", request.Email);
            parameters.Add("@PositionAppliedFor", request.PositionAppliedFor);
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@DepartmentId", request.DepartmentId);
            parameters.Add("@DesignationId", request.DesignationId);
            parameters.Add("@ApplicationDate", request.ApplicationDate);
            parameters.Add("@InterviewDate", request.InterviewDate);
            parameters.Add("@InterviewTime", request.InterviewTime);
            parameters.Add("@SourceOfApplication", request.SourceOfApplication);
            parameters.Add("@CurrentLocation", request.CurrentLocation);
            parameters.Add("@ExpectedCTC", request.ExpectedCTC);
            parameters.Add("@CurrentCTC", request.CurrentCTC);
            parameters.Add("@NoticePeriod", request.NoticePeriod);
            parameters.Add("@TotalExperienceYears", request.TotalExperienceYears);
            parameters.Add("@TotalExperienceMonths", request.TotalExperienceMonths);
            parameters.Add("@ProfilePhoto", request.ProfilePhoto);
            parameters.Add("@CreatedBy", request.CreatedBy);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_RegisterCandidateInterviewApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result;
        }


        public async Task<dynamic> SaveCandidateExperienceAsync(
        CandidateExperienceRequest request)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add(
                "@CandidateExperienceId",
                request.CandidateExperienceId);

            parameters.Add(
                "@CandidateInterviewId",
                request.CandidateInterviewId);

            parameters.Add(
                "@OrganizationName",
                request.OrganizationName);

            parameters.Add(
                "@Designation",
                request.Designation);

            parameters.Add(
                "@FromDate",
                request.FromDate);

            parameters.Add(
                "@ToDate",
                request.ToDate);

            parameters.Add(
                "@TotalDuration",
                request.TotalDuration);

            parameters.Add(
                "@CreatedBy",
                request.CreatedBy);

            parameters.Add(
                "@ModifiedBy",
                request.ModifiedBy);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SP_SaveCandidateExperienceApp",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

            return result;
        }


        // ========================================================
        // GET EXPERIENCE LIST
        // ========================================================
        public async Task<IEnumerable<dynamic>> GetCandidateExperienceAsync(
            int candidateInterviewId)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add(
                "@CandidateInterviewId",
                candidateInterviewId);

            var result =
                await connection.QueryAsync<dynamic>(
                    "SP_GetCandidateExperienceApp",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

            return result;
        }

        // save and update skill 
        public async Task<dynamic> SaveCandidateSkillAsync(
        CandidateSkillRequest request)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add(
                "@CandidateInterviewId",
                request.CandidateInterviewId);

            parameters.Add(
                "@SkillNames",
                request.SkillNames);

            parameters.Add(
                "@CreatedBy",
                request.CreatedBy);

            parameters.Add(
                "@ModifiedBy",
                request.ModifiedBy);

            var result =
                await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SP_SaveCandidateSkillApp",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

            return result;
        }


        // ========================================================
        // GET SKILLS
        // ========================================================
        public async Task<dynamic> GetCandidateSkillAsync(
            int candidateInterviewId)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add(
                "@CandidateInterviewId",
                candidateInterviewId);

            var result =
            await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_GetCandidateSkillApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        // ========================================================
        // SAVE / UPDATE DOCUMENT
        // ========================================================
        public async Task<dynamic> SaveDocumentAsync(
            InterviewDocumentMasterRequest request)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();

            parameters.Add(
                "@DocumentId",
                request.DocumentId);

            parameters.Add(
                "@DocumentName",
                request.DocumentName);

            parameters.Add(
                "@CreatedBy",
                request.CreatedBy);

            parameters.Add(
                "@ModifiedBy",
                request.ModifiedBy);

            var result =
                await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SP_SaveInterviewDocumentMaster",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

            return result;
        }

        // GET DOCUMENTS
        // ========================================================
        public async Task<IEnumerable<dynamic>> GetDocumentsAsync()
        {
            using var connection = _context.CreateConnection();
            var result =
                await connection.QueryAsync<dynamic>(
                    "SP_GetInterviewDocumentMaster",
                    commandType: CommandType.StoredProcedure
                );

            return result;
        }


        // SAVE / UPDATE document verification
        public async Task<dynamic> SaveCandidateDocumentVerificationAsync(
            CandidateDocumentVerificationRequest request)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();

            parameters.Add(
                "@CandidateDocumentVerificationId",
                request.CandidateDocumentVerificationId);

            parameters.Add(
                "@CandidateInterviewId",
                request.CandidateInterviewId);

            parameters.Add(
                "@DocumentId",
                request.DocumentId);

            parameters.Add(
                "@IsVerified",
                request.IsVerified);

            parameters.Add(
                "@OtherDocument",
                request.OtherDocument);

            parameters.Add(
                "@Remarks",
                request.Remarks);

            parameters.Add(
                "@VerifiedBy",
                request.VerifiedBy);

            parameters.Add(
                "@VerifiedDate",
                request.VerifiedDate);

            parameters.Add(
                "@CreatedBy",
                request.CreatedBy);

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_SaveCandidateDocumentVerificationApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }


        public async Task<IEnumerable<dynamic>>
            GetCandidateDocumentVerificationAsync(
                int candidateInterviewId)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add(
                "@CandidateInterviewId",
                candidateInterviewId);

            return await connection.QueryAsync<dynamic>(
                "SP_GetCandidateDocumentVerificationApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }


        public async Task<dynamic>
            DeleteCandidateDocumentVerificationAsync(
                int candidateDocumentVerificationId)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add(
                "@CandidateDocumentVerificationId",
                candidateDocumentVerificationId);

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_DeleteCandidateDocumentVerificationApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }



        // =========================================================
        // SAVE / UPDATE
        // =========================================================

        public async Task<dynamic> SaveAssessmentAsync(
            CandidateInterviewAssessmentRequest request)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add(
                "@AssessmentId",
                request.AssessmentId);

            parameters.Add(
                "@CandidateInterviewId",
                request.CandidateInterviewId);

            parameters.Add(
                "@ParameterName",
                request.ParameterName);

            parameters.Add(
                "@Rating",
                request.Rating);

            parameters.Add(
                "@Remarks",
                request.Remarks);

            parameters.Add(
                "@CreatedBy",
                request.CreatedBy);

            parameters.Add(
                "@ModifiedBy",
                request.ModifiedBy);


            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_SaveCandidateInterviewAssessmentApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }


        // =========================================================
        // GET
        // =========================================================

        public async Task<IEnumerable<dynamic>> GetAssessmentAsync(
            int candidateInterviewId)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add(
                "@CandidateInterviewId",
                candidateInterviewId);


            return await connection.QueryAsync<dynamic>(
                "SP_GetCandidateInterviewAssessmentApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }


        // =========================================================
        // DELETE
        // =========================================================

        public async Task<dynamic> DeleteAssessmentAsync(
            int assessmentId)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add(
                "@AssessmentId",
                assessmentId);


            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_DeleteCandidateInterviewAssessmentApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }




        // finally save 


        public async Task<dynamic> SaveCandidateInterviewFinalAsync(
    SaveCandidateInterviewFinalRequest request)
        {
            var parameters = new DynamicParameters();

            using var connection = _context.CreateConnection();

            // =====================================================
            // CANDIDATE ID
            // 0 / NULL = CREATE
            // > 0      = UPDATE
            // =====================================================

            parameters.Add(
                "@CandidateInterviewId",
                request.CandidateInterviewId,
                DbType.Int32);


            // =====================================================
            // CANDIDATE
            // =====================================================

            parameters.Add(
                "@CandidateName",
                request.CandidateName);

            parameters.Add(
                "@Gender",
                request.Gender);

            parameters.Add(
                "@DateOfBirth",
                request.DateOfBirth);

            parameters.Add(
                "@MobileNumber",
                request.MobileNumber);

            parameters.Add(
                "@Email",
                request.Email);

            parameters.Add(
                "@PositionAppliedFor",
                request.PositionAppliedFor);

            parameters.Add(
                "@CompanyId",
                request.CompanyId);

            parameters.Add(
                "@BranchId",
                request.BranchId);

            parameters.Add(
                "@DepartmentId",
                request.DepartmentId);

            parameters.Add(
                "@DesignationId",
                request.DesignationId);

            parameters.Add(
                "@ApplicationDate",
                request.ApplicationDate);

            parameters.Add(
                "@InterviewDate",
                request.InterviewDate);

            parameters.Add(
                "@InterviewTime",
                request.InterviewTime);

            parameters.Add(
                "@SourceOfApplication",
                request.SourceOfApplication);

            parameters.Add(
                "@CurrentLocation",
                request.CurrentLocation);

            parameters.Add(
                "@ExpectedCTC",
                request.ExpectedCTC);

            parameters.Add(
                "@CurrentCTC",
                request.CurrentCTC);

            parameters.Add(
                "@NoticePeriod",
                request.NoticePeriod);

            parameters.Add(
                "@TotalExperienceYears",
                request.TotalExperienceYears);

            parameters.Add(
                "@TotalExperienceMonths",
                request.TotalExperienceMonths);

            parameters.Add(
                "@ProfilePhoto",
                request.ProfilePhoto);


            // =====================================================
            // SKILLS
            // =====================================================

            parameters.Add(
                "@SkillNames",
                request.SkillNames);


            // =====================================================
            // FINAL RECOMMENDATION
            // =====================================================

            parameters.Add(
                "@FinalRecommendation",
                request.FinalRecommendation);

            parameters.Add(
                "@OtherRecommendation",
                request.OtherRecommendation);

            parameters.Add(
                "@RejectionReason",
                request.RejectionReason);


            // =====================================================
            // JSON DATA
            // =====================================================

            parameters.Add(
                "@EducationJson",
                JsonSerializer.Serialize(
                    request.Education ?? new List<CandidateEducationItem>()));

            parameters.Add(
                "@ExperienceJson",
                JsonSerializer.Serialize(
                    request.Experience ?? new List<CandidateExperienceItem>()));

            parameters.Add(
                "@DocumentsJson",
                JsonSerializer.Serialize(
                    request.Documents ?? new List<CandidateDocumentItem>()));

            parameters.Add(
                "@AssessmentJson",
                JsonSerializer.Serialize(
                    request.Assessments ?? new List<CandidateAssessmentItem>()));


            // =====================================================
            // USER
            // =====================================================

            parameters.Add(
                "@CreatedBy",
                request.CreatedBy);


            // =====================================================
            // EXECUTE STORED PROCEDURE
            // =====================================================

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_SaveCandidateInterviewFinalApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<dynamic> GetCandidateInterviewFinalAsync(
        GetCandidateInterviewRequest request)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@FromDate", request.FromDate);
            parameters.Add("@ToDate", request.ToDate);
            parameters.Add("@CandidateInterviewId", request.CandidateInterviewId);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetCandidateInterviewFinalApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var candidate = (await multi.ReadAsync<dynamic>()).ToList();
            // If SP returned only Status + Message
            if (candidate.Count > 0 &&
                candidate[0] is IDictionary<string, object> firstRow &&
                firstRow.ContainsKey("Status") &&
                firstRow.ContainsKey("Message"))
            {
                return new
                {
                    status = firstRow["Status"],
                    message = firstRow["Message"],
                    data = new object[0]
                };
            }

            var education = (await multi.ReadAsync<dynamic>()).ToList();
            var experience = (await multi.ReadAsync<dynamic>()).ToList();
            var skills = (await multi.ReadAsync<dynamic>()).ToList();
            var documents = (await multi.ReadAsync<dynamic>()).ToList();
            var assessments = (await multi.ReadAsync<dynamic>()).ToList();

            return new
            {
                status = 1,
                message = "Candidate interview details fetched successfully.",

                data = new
                {
                    Candidate = candidate,
                    Education = education,
                    Experience = experience,
                    Skills = skills,
                    Documents = documents,
                    Assessments = assessments
                }
            };
        }



        public async Task<dynamic> ConvertSelectedCandidateToEmployeeAsync(
            ConvertSelectedCandidateRequest request)
        {
            var parameters = new DynamicParameters();
            using var connection = _context.CreateConnection();

            parameters.Add(
                "@CandidateInterviewId",
                request.CandidateInterviewId
            );

            parameters.Add(
                "@UserName",
                request.UserName
            );

            parameters.Add(
                "@PasswordHash",
                request.PasswordHash
            );

            parameters.Add(
                "@RoleId",
                request.RoleId
            );

            parameters.Add(
                "@CreatedBy",
                request.CreatedBy
            );

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_ConvertSelectedCandidateToEmployee",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }




        public async Task<dynamic> UpdateCandidateInterviewStatusAsync(
        UpdateCandidateInterviewStatusRequest request)
        {
            var parameters = new DynamicParameters();

            parameters.Add(
                "@CandidateInterviewId",
                request.CandidateInterviewId
            );

            parameters.Add(
                "@CurrentStage",
                request.CurrentStage
            );

            parameters.Add(
                "@InterviewStatus",
                request.InterviewStatus
            );

            parameters.Add(
                "@FinalRecommendation",
                request.FinalRecommendation
            );

            parameters.Add(
                "@OtherRecommendation",
                request.OtherRecommendation
            );

            parameters.Add(
                "@RejectionReason",
                request.RejectionReason
            );

            parameters.Add(
                "@InterviewPanelRemark",
                request.InterviewPanelRemark
            );

            parameters.Add(
                "@ModifiedBy",
                request.ModifiedBy
            );

            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "SP_UpdateCandidateInterviewStatusApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // Result 1: Status + Message
            var response =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            // Result 2: Candidate + Employee information
            var candidate =
                await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new
            {
                Status = response?.Status,
                Message = response?.Message,
                Candidate = candidate
            };
        }


        public async Task<dynamic> DeactivateCandidateInterviewAsync(
            int candidateInterviewId,
            int? modifiedBy)
        {
            var parameters = new DynamicParameters();

            parameters.Add(
                "@CandidateInterviewId",
                candidateInterviewId,
                DbType.Int32
            );

            parameters.Add(
                "@ModifiedBy",
                modifiedBy,
                DbType.Int32
            );

            using var connection = _context.CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_DeactivateCandidateInterview",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }















    }
}