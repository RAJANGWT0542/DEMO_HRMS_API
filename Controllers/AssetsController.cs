using Microsoft.AspNetCore.Mvc;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Request;
using HRManagement.API.Models.Common;

namespace HRManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetController : ControllerBase
    {
        private readonly IAssetsRepository _repository;

        public AssetController(
            IAssetsRepository repository)
        {
            _repository = repository;
        }

        // POST: api/AssetCategory/Create
        [HttpPost("category_create")]
        public async Task<IActionResult> CreateAssetCategory(
            [FromBody] AssetCategoryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CategoryName))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Category name is required."
                });
            }

            var response =
                await _repository.CreateAssetCategory(request);

            return Ok(response);
        }

        // PUT: api/AssetCategory/Update
        [HttpPost("category_update")]
        public async Task<IActionResult> UpdateAssetCategory(
            [FromBody] AssetCategoryRequest request)
        {
            if (request.CategoryId == null || request.CategoryId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid CategoryId is required."
                });
            }

            if (string.IsNullOrWhiteSpace(request.CategoryName))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Category name is required."
                });
            }

            var response =
                await _repository.UpdateAssetCategory(request);

            return Ok(response);
        }

        // GET: api/AssetCategory/Get
        [HttpGet("category_get")]
        public async Task<IActionResult> GetAssetCategories()
        {
            var response =
                await _repository.GetAssetCategories();

            return Ok(response);
        }

        // PUT: api/AssetCategory/UpdateStatus
        [HttpPost("active_inactive_assets_category")]
        public async Task<IActionResult> UpdateAssetCategoryStatus(
            [FromBody] UpdateAssetCategoryStatusRequest request)
        {
            if (request.CategoryId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid CategoryId is required."
                });
            }

            var response =
                await _repository.UpdateAssetCategoryStatus(request);

            return Ok(response);
        }

        [HttpPost("assets_create")]
        public async Task<IActionResult> CreateAsset(
            [FromBody] AssetRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.AssetName) ||
                !request.CategoryId.HasValue ||
                request.CategoryId <= 0)
            {
                return BadRequest(new
                {
                    status = 0,
                    message = "AssetName and valid CategoryId are required."
                });
            }

            var response = await _repository.CreateAsset(request);
            return Ok(response);
        }


        [HttpPost("assets_update")]
        public async Task<IActionResult> UpdateAsset(
                [FromBody] AssetRequest request)
        {
            if (request == null || request.AssetId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid AssetId is required."
                });
            }

            var response = await _repository.UpdateAsset(request);

            return Ok(response);
        }

        [HttpGet("assets_get")]
        public async Task<IActionResult> GetAssets(
            [FromQuery] AssetRequest request)
        {
            if (request.FromDate.HasValue &&
                request.ToDate.HasValue &&
                request.FromDate.Value.Date > request.ToDate.Value.Date)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "FromDate cannot be greater than ToDate."
                });
            }

            var response = await _repository.GetAssets(request);
            return Ok(response);
        }


        [HttpPost("active_inactive_assets")]
        public async Task<IActionResult> UpdateAssetStatus(
            [FromBody] AssetStatusRequest request)
        {
            if (request == null || request.AssetId <= 0)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid AssetId is required."
                });
            }

            var response = await _repository.UpdateAssetStatus(request);
            return Ok(response);
        }

        [HttpPost("assets_allocation_manage")]
        public async Task<IActionResult> ManageAssetAllocation(
            [FromBody] AssetAllocationRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Action))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Action is required."
                });
            }

            var action = request.Action.Trim().ToUpperInvariant();

            if (action == "CREATE" &&
                (!request.AssetId.HasValue || request.AssetId <= 0 ||
                 !request.EmployeeId.HasValue || request.EmployeeId <= 0))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid AssetId and EmployeeId are required."
                });
            }

            if (action == "UPDATE" &&
                (!request.AllocationId.HasValue ||
                 request.AllocationId <= 0))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Valid AllocationId is required."
                });
            }

            if (action == "STATUS" &&
                (!request.AllocationId.HasValue ||
                 request.AllocationId <= 0 ||
                 string.IsNullOrWhiteSpace(request.AllocationStatus)))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "AllocationId and AllocationStatus are required."
                });
            }

            if (action == "GET" &&
                request.FromDate.HasValue &&
                request.ToDate.HasValue &&
                request.FromDate.Value.Date > request.ToDate.Value.Date)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "FromDate cannot be greater than ToDate."
                });
            }

            if (action is not ("CREATE" or "UPDATE" or "GET" or "STATUS"))
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = "Invalid Action. Use CREATE, UPDATE, GET, or STATUS."
                });
            }

            request.Action = action;

            var response = await _repository.ManageAssetAllocation(request);

            return Ok(response);
        }

        [HttpGet("assets_dashboard_summary")]
        public async Task<IActionResult> GetAssetDashboardSummary(
            [FromQuery] string? branchIds,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate)
        {
            var request = new AssetDashboardSummaryRequest
            {
                BranchIds = branchIds,
                FromDate = fromDate,
                ToDate = toDate
            };

            var response =
                await _repository.GetAssetDashboardSummary(request);

            if (response.Status == 0)
                return BadRequest(response);

            return Ok(response);
        }


        [HttpGet("asset-allocations")]
        public async Task<IActionResult> GetAssetAllocationsByEmployeeIds(
        [FromQuery] string employeeIds)
        {
            if (string.IsNullOrWhiteSpace(employeeIds))
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Please provide EmployeeIds.",
                    Data = null
                });
            }

            // Validate multiple EmployeeIds
            var validEmployeeIds = employeeIds
                .Split(',')
                .All(id => int.TryParse(id.Trim(), out var value) && value > 0);

            if (!validEmployeeIds)
            {
                return BadRequest(new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Invalid EmployeeIds. Provide comma-separated positive integer IDs.",
                    Data = null
                });
            }

            var request = new GetAssetAllocationsByEmployeeIdsRequest
            {
                EmployeeIds = employeeIds
            };

            var response = await _repository
                .GetAssetAllocationsByEmployeeIds(request);

            return response.Status == 1
                ? Ok(response)
                : BadRequest(response);
        }




    }
}