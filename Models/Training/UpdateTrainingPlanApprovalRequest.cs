
using System.ComponentModel.DataAnnotations;

namespace HRManagement.API.Models.Training
{
    public class UpdateTrainingPlanApprovalRequest
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int PlanId { get; set; }

        [Required]
        [RegularExpression(
        "^(Pending|Approved)$",
            ErrorMessage = "Status must be Pending or Approved.")]
        public string Status { get; set; } = "Pending";

        public int? ApprovedBy { get; set; }
    }
}
