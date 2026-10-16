
using System.ComponentModel.DataAnnotations;

namespace HRManagement.API.Models.Training
{
    public class TrainingTileMasterRequest
    {
        public int TileId { get; set; } = 0;

        [Required]
        [StringLength(200)]
        public string TileName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public int? CompanyId { get; set; }

        public int? BranchId { get; set; }

        public int? CreatedBy { get; set; }
    }
}
