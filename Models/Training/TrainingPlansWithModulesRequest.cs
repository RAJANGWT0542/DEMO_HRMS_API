
using System.ComponentModel.DataAnnotations;

namespace HRManagement.API.Models.Training
{
    public class TrainingPlansWithModulesRequest
    {
        public int? PlanId { get; set; }

        public int? CompanyId { get; set; }

        public int? BranchId { get; set; }

        public bool? IsExisting { get; set; }

        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 5000)]
        public int PageSize { get; set; } = 10;
    }
}
