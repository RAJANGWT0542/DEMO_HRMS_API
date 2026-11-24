using HRManagement.API.Interfaces;
using HRManagement.API.Models.Company;
using HRManagement.API.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    // [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanyController(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        [HttpPost("AddCompany")]
        public async Task<IActionResult> AddCompany([FromBody] AddCompanyRequest request)
        {
            var response = await _companyRepository.AddCompany(request);
            return Ok(response);
        }

        [HttpPost("AddBranch")]
        public async Task<IActionResult> AddBranch([FromBody] AddBranchRequest request)
        {
            var response = await _companyRepository.AddBranch(request);
            return Ok(response);
        }


        [HttpPost("UpdateBranch")]
        public async Task<IActionResult> UpdateBranch(
        [FromBody] UpdateBranchRequest request)
        {
            var response = await _companyRepository.UpdateBranch(request);
            return Ok(response);
        }


        [HttpPost("AddDepartment")]
        public async Task<IActionResult> AddDepartment([FromBody] AddDepartmentRequest request)
        {
            var response = await _companyRepository.AddDepartment(request);
            return Ok(response);
        }


        [HttpPost("UpdateDepartment")]
        public async Task<IActionResult> UpdateDepartment(
        [FromBody] UpdateDepartmentRequest request)
        {
            var response = await _companyRepository.UpdateDepartment(request);
            return Ok(response);
        }



        [HttpPost("AddDesignation")]
        public async Task<IActionResult> AddDesignation([FromBody] AddDesignationRequest request)
        {
            var response = await _companyRepository.AddDesignation(request);
            return Ok(response);
        }

        [HttpPost("UpdateDesignation")]
        public async Task<IActionResult> UpdateDesignation(
        [FromBody] UpdateDesignationRequest request)
        {
            var response = await _companyRepository.UpdateDesignation(request);
            return Ok(response);
        }



        [HttpPost("AddRole")]
        public async Task<IActionResult> AddRole([FromBody] AddRoleRequest request)
        {
            var response = await _companyRepository.AddRole(request);
            return Ok(response);
        }



        [HttpPost("AddShift")]
        public async Task<IActionResult> AddShift([FromBody] AddShiftRequest request)
        {
            var response = await _companyRepository.AddShift(request);
            return Ok(response);
        }

        [HttpGet("get-all-shift")]
        public async Task<IActionResult> GetShifts([FromQuery] bool? isActive = null)
        {
            try
            {
                var response = await _companyRepository.GetShiftsAsync(isActive);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        status = 0,
                        message = ex.Message
                    }
                );
            }
        }


        [HttpGet("get-all-company")]
        public async Task<IActionResult> GetAllCompany()
        {
            try
            {
                var response = await _companyRepository.GetAllCompanyAsync();

                if (response.Status == 0)
                    return BadRequest(response);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = ex.Message
                });
            }
        }


        [HttpPost("UpdateShift")]
        public async Task<IActionResult> UpdateShift(
        [FromBody] UpdateShiftRequest request)
        {
            var response = await _companyRepository.UpdateShift(request);
            return Ok(response);
        }

        [HttpPost("update-geo-location-service")]
        public async Task<IActionResult> UpdateBranchGeoLocationService(
        [FromBody] UpdateBranchGeoLocationServiceRequest request)
        {
            if (request == null || request.BranchId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid BranchId is required."
                });
            }

            var result = await _companyRepository.UpdateBranchGeoLocationService(request);

            return Ok(result);
        }

    }
}