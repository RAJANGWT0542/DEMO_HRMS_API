using HRManagement.API.Interfaces;
using HRManagement.API.Models.Company;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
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


        [HttpPost("AddDepartment")]
        public async Task<IActionResult> AddDepartment([FromBody] AddDepartmentRequest request)
        {
            var response = await _companyRepository.AddDepartment(request);
            return Ok(response);
        }



        [HttpPost("AddDesignation")]
        public async Task<IActionResult> AddDesignation([FromBody] AddDesignationRequest request)
        {
            var response = await _companyRepository.AddDesignation(request);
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

    }
}