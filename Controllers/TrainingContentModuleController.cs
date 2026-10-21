
using HRManagement.API.Models;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Training;
using HRManagement.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainingContentModuleController : ControllerBase
    {
        private readonly ITrainingContentModuleRepository _repository;

        public TrainingContentModuleController(
            ITrainingContentModuleRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("SaveTrainingContentModule")]
        public async Task<IActionResult> SaveTrainingContentModule(
            [FromBody] TrainingContentModuleRequest request)
        {
            try
            {
                var result = await _repository.SaveTrainingContentModuleAsync(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = false,
                    Message = ex.Message
                });
            }
        }



        [HttpGet("GetTrainingContentModules")]
        public async Task<IActionResult> GetTrainingContentModules(
            [FromQuery] GetTrainingContentModulesRequest request)
        {
            try
            {
                var result = await _repository
                    .GetTrainingContentModulesAsync(request);

                return Ok(result);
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


        [HttpPost("InsertUpdateTrainingTileMaster")]
        public async Task<IActionResult> InsertUpdateTrainingTileMaster(
            [FromBody] TrainingTileMasterRequest request)
        {
            try
            {
                var result = await _repository
                    .InsertUpdateTrainingTileMasterAsync(request);

                return Ok(result);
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




        [HttpGet("GetTrainingTileMaster")]
        public async Task<IActionResult> GetTrainingTileMaster(
            [FromQuery] GetTrainingTileMasterRequest request)
        {
            try
            {
                var result = await _repository.GetTrainingTileMasterAsync(request);
                return Ok(result);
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



        [HttpPost("SaveUpdateTrainingPlan")]
        public async Task<IActionResult> SaveUpdateTrainingPlan(
            [FromBody] SaveUpdateTrainingPlanRequest request)
        {
            try
            {
                var result = await _repository.SaveUpdateTrainingPlanAsync(request);
                int status = Convert.ToInt32(result.Status);
                var response = new
                {
                    Status = status,
                    Message = (string)result.Message,
                    PlanId = (int)result.PlanId
                };

                return status == 1
                    ? Ok(response)
                    : BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = 0,
                    Message = ex.Message,
                    PlanId = 0
                });
            }
        }



        [HttpGet("GetTrainingPlans")]
        public async Task<IActionResult> GetTrainingPlansWithModules(
            [FromQuery] TrainingPlansWithModulesRequest request)
        {
            try
            {
                var result = await _repository.GetTrainingPlansWithModulesAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = 0,
                    Message = ex.Message
                });
            }
        }




        [HttpPost("UpdateTrainingPlanApproval")]
        public async Task<IActionResult> UpdateTrainingPlanApproval(
            [FromBody] UpdateTrainingPlanApprovalRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "Invalid request.",
                        Errors = ModelState
                            .Where(x => x.Value?.Errors.Count > 0)
                            .ToDictionary(
                                x => x.Key,
                                x => x.Value!.Errors
                                    .Select(e => e.ErrorMessage)
                                    .ToArray())
                    });
                }

                var result =
                    await _repository.UpdateTrainingPlanApprovalAsync(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = 0,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("GetTrainingDashboard")]
        public async Task<IActionResult> GetTrainingDashboard(
            [FromQuery] TrainingDashboardRequest request)
        {
            var response =
                await _repository.GetTrainingDashboardAsync(request);

            return Ok(response);
        }






    }
}
