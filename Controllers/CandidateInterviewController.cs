using HRManagement.API.Interfaces;
using HRManagement.API.Models;
using HRManagement.API.Models.Candidate;
using HRManagement.API.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CandidateInterviewController : ControllerBase
    {
        private readonly ICandidateInterviewRepository _repository;
        public CandidateInterviewController(ICandidateInterviewRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("candidate-register")]
        public async Task<IActionResult> RegisterCandidate([FromBody] RegisterCandidateRequest request)
        {
            try
            {
                var result = await _repository.RegisterCandidateAsync(request);
                if (result == null)
                {
                    return StatusCode(500, new
                    {
                        status = 0,
                        message = "No response received from database."
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An unexpected error occurred.",
                    details = ex.Message
                });
            }
        }


        [HttpPost("save-experience")]
        public async Task<IActionResult> SaveExperience(
        [FromBody] CandidateExperienceRequest request)
        {
            try
            {
                if (request.CandidateInterviewId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CandidateInterviewId is required."
                    });
                }

                var result =
                    await _repository.SaveCandidateExperienceAsync(request);

                if (result == null)
                {
                    return StatusCode(500, new
                    {
                        status = 0,
                        message = "No response received from database."
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An unexpected error occurred.",
                    details = ex.Message
                });
            }
        }

        // ========================================================
        // GET EXPERIENCE LIST
        // ========================================================
        [HttpGet("list-experience")]
        public async Task<IActionResult> GetExperience(
            [FromQuery] int candidateInterviewId)
        {
            try
            {
                if (candidateInterviewId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CandidateInterviewId is required."
                    });
                }

                var result =
                    await _repository.GetCandidateExperienceAsync(
                        candidateInterviewId);

                return Ok(new
                {
                    status = 1,
                    message = "Candidate experience fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An unexpected error occurred.",
                    details = ex.Message
                });
            }
        }


        [HttpPost("save-skill")]
        public async Task<IActionResult> SaveSkill(
        [FromBody] CandidateSkillRequest request)
        {
            try
            {
                if (request.CandidateInterviewId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CandidateInterviewId is required."
                    });
                }

                var result =
                    await _repository.SaveCandidateSkillAsync(request);

                if (result == null)
                {
                    return StatusCode(500, new
                    {
                        status = 0,
                        message = "No response received from database."
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An unexpected error occurred.",
                    details = ex.Message
                });
            }
        }


        // ========================================================
        // GET SKILLS
        // ========================================================
        [HttpGet("get-skill")]
        public async Task<IActionResult> GetSkill(
            [FromQuery] int candidateInterviewId)
        {
            try
            {
                if (candidateInterviewId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CandidateInterviewId is required."
                    });
                }

                var result =
                    await _repository.GetCandidateSkillAsync(
                        candidateInterviewId);

                if (result == null)
                {
                    return Ok(new
                    {
                        status = 1,
                        message = "No skills found.",
                        data = (object?)null
                    });
                }

                return Ok(new
                {
                    status = 1,
                    message = "Candidate skills fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An unexpected error occurred.",
                    details = ex.Message
                });
            }
        }



        // SAVE / UPDATE DOCUMENT
        // ========================================================
        [HttpPost("save-document")]
        public async Task<IActionResult> SaveDocument(
            [FromBody] InterviewDocumentMasterRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.DocumentName))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "DocumentName is required."
                    });
                }

                var result =
                    await _repository.SaveDocumentAsync(request);

                if (result == null)
                {
                    return StatusCode(500, new
                    {
                        status = 0,
                        message = "No response received from database."
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An unexpected error occurred.",
                    details = ex.Message
                });
            }
        }


        // ========================================================
        // GET ALL ACTIVE DOCUMENTS
        // ========================================================
        [HttpGet("list-document")]
        public async Task<IActionResult> GetDocuments()
        {
            try
            {
                var result =
                    await _repository.GetDocumentsAsync();

                return Ok(new
                {
                    status = 1,
                    message = "Documents fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An unexpected error occurred.",
                    details = ex.Message
                });
            }
        }


        // SAVE / UPDATE DOCUMENT VERIFICATION
        // POST: api/CandidateDocumentVerification/save
        // =========================================================

        [HttpPost("save-document-verification")]
        public async Task<IActionResult> SaveDocumentVerification(
            [FromBody] CandidateDocumentVerificationRequest request)
        {
            try
            {
                if (request.CandidateInterviewId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CandidateInterviewId is required."
                    });
                }

                if (request.DocumentId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "DocumentId is required."
                    });
                }
                var result = await _repository.SaveCandidateDocumentVerificationAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while saving document verification.",
                    details = ex.Message
                });
            }
        }


        // =========================================================
        // GET CANDIDATE DOCUMENTS
        // GET: api/CandidateDocumentVerification/list?candidateInterviewId=1
        // =========================================================

        [HttpGet("list-document-verification")]
        public async Task<IActionResult> GetList(
            [FromQuery] int candidateInterviewId)
        {
            try
            {
                if (candidateInterviewId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CandidateInterviewId is required."
                    });
                }


                var result =
                    await _repository
                        .GetCandidateDocumentVerificationAsync(
                            candidateInterviewId);


                return Ok(new
                {
                    status = 1,
                    message = "Candidate document verification list fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while fetching document verification.",
                    details = ex.Message
                });
            }
        }


        // DELETE DOCUMENT VERIFICATION
        // DELETE: api/CandidateDocumentVerification/delete/1

        [HttpPost("delete/{candidateDocumentVerificationId}")]
        public async Task<IActionResult> Delete(
            int candidateDocumentVerificationId)
        {
            try
            {
                if (candidateDocumentVerificationId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CandidateDocumentVerificationId is required."
                    });
                }


                var result =
                    await _repository
                        .DeleteCandidateDocumentVerificationAsync(
                            candidateDocumentVerificationId);


                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while deleting document verification.",
                    details = ex.Message
                });
            }
        }


        // =========================================================
        // SAVE / UPDATE
        // POST:
        // api/CandidateInterviewAssessment/save
        // =========================================================

        [HttpPost("save-candidate-interview-assessment")]
        public async Task<IActionResult> Save(
            [FromBody] CandidateInterviewAssessmentRequest request)
        {
            try
            {
                if (request.CandidateInterviewId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CandidateInterviewId is required."
                    });
                }


                if (string.IsNullOrWhiteSpace(request.ParameterName))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "ParameterName is required."
                    });
                }


                if (request.Rating.HasValue &&
                    (request.Rating < 1 || request.Rating > 5))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Rating must be between 1 and 5."
                    });
                }


                var result =
                    await _repository.SaveAssessmentAsync(request);


                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while saving interview assessment.",
                    details = ex.Message
                });
            }
        }


        // =========================================================
        // GET
        // GET:
        // api/CandidateInterviewAssessment/list?candidateInterviewId=1
        // =========================================================

        [HttpGet("list-candidate-interview-assessment")]
        public async Task<IActionResult> GetAssessment(
            [FromQuery] int candidateInterviewId)
        {
            try
            {
                if (candidateInterviewId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CandidateInterviewId is required."
                    });
                }


                var result =
                    await _repository.GetAssessmentAsync(
                        candidateInterviewId);


                return Ok(new
                {
                    status = 1,
                    message = "Interview assessment list fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while fetching interview assessment.",
                    details = ex.Message
                });
            }
        }

        // api/CandidateInterviewAssessment/delete/1

        [HttpPost("delete/{assessmentId}")]
        public async Task<IActionResult> DeleteAssessment(
            int assessmentId)
        {
            try
            {
                if (assessmentId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "AssessmentId is required."
                    });
                }


                var result =
                    await _repository.DeleteAssessmentAsync(
                        assessmentId);


                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while deleting interview assessment.",
                    details = ex.Message
                });
            }
        }




        [HttpPost("final-save")]
        public async Task<IActionResult> FinalSave(
            [FromBody] SaveCandidateInterviewFinalRequest request)
        {
            try
            {
                var result =
                    await _repository.SaveCandidateInterviewFinalAsync(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while saving candidate interview.",
                    details = ex.Message
                });
            }
        }


        [HttpGet("get-interview-candidate")]
        public async Task<IActionResult> GetCandidateInterviewFinal(
            [FromQuery] int companyId,
            [FromQuery] int branchId,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null,
            [FromQuery] int? candidateInterviewId = null)
        {
            try
            {
                var request = new GetCandidateInterviewRequest
                {
                    CompanyId = companyId,
                    BranchId = branchId,
                    FromDate = fromDate,
                    ToDate = toDate,
                    CandidateInterviewId = candidateInterviewId
                };

                var result =
                    await _repository.GetCandidateInterviewFinalAsync(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while fetching candidate interview.",
                    details = ex.Message
                });
            }
        }


        [HttpPost("convert-selected-to-employee")]
        public async Task<IActionResult> ConvertSelectedToEmployee(
            [FromBody] ConvertSelectedCandidateRequest request)
        {
            try
            {
                if (request.CandidateInterviewId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CandidateInterviewId is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(request.UserName))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "UserName is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(request.PasswordHash))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "PasswordHash is required."
                    });
                }

                if (request.RoleId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "RoleId is required."
                    });
                }

                if (request.CreatedBy <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CreatedBy is required."
                    });
                }

                var result =
                    await _repository.ConvertSelectedCandidateToEmployeeAsync(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while converting candidate to employee.",
                    details = ex.Message
                });
            }
        }


        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateCandidateInterviewStatus(
            [FromBody] UpdateCandidateInterviewStatusRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Request is required."
                    });
                }

                if (request.CandidateInterviewId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CandidateInterviewId is required."
                    });
                }

                var result =
                    await _repository.UpdateCandidateInterviewStatusAsync(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while updating candidate interview status.",
                    details = ex.Message
                });
            }
        }




        [HttpPost("deactivate-candidate-interview")]
        public async Task<IActionResult> DeactivateCandidateInterview(
                [FromQuery] int candidateInterviewId,
                [FromQuery] int? modifiedBy = null)
        {
            try
            {
                if (candidateInterviewId <= 0)
                {
                    return BadRequest(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "CandidateInterviewId is required.",
                        Data = null
                    });
                }

                var result =
                    await _repository.DeactivateCandidateInterviewAsync(
                        candidateInterviewId,
                        modifiedBy
                    );

                if (result == null)
                {
                    return NotFound(new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "Candidate interview record not found.",
                        Data = null
                    });
                }

                return Ok(new ApiResponse<dynamic>
                {
                    Status = result.Status,
                    Message = result.Message,
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null
                });
            }
        }





    }
}
