
using System.ComponentModel.DataAnnotations;

namespace HRManagement.API.Models.Training
{
    public class TrainingContentModuleRequest
    {
        public int ModuleId { get; set; } = 0;

        [Required]
        [StringLength(200)]
        public string ModuleTopic { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int BranchId { get; set; }

        public int? CreatedBy { get; set; }
    }
}
