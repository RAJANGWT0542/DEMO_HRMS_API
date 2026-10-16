
namespace HRManagement.API.Models.Training
{
    public class GetTrainingTileMasterRequest
    {
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? TileId { get; set; }
        public bool? IsActive { get; set; }
    }
}
