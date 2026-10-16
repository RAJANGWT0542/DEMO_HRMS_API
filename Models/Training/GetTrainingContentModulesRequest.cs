
namespace HRManagement.API.Models.Training
{
    public class GetTrainingContentModulesRequest
    {
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? ModuleId { get; set; }
        public bool? IsActive { get; set; }
    }
}
